using PeluAR.Application.Common;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Availability;

public sealed class AvailabilityService(
    IRepository<Branch> branches,
    IRepository<Service> services,
    IRepository<Professional> professionals,
    IRepository<Schedule> schedules,
    IRepository<TimeOff> timeOffs,
    IRepository<Appointment> appointments,
    TimeProvider timeProvider) : IAvailabilityService
{
    // shortcut: start times align to 15-minute steps; upgrade if arbitrary starts are required.
    private const int SlotStepMinutes = 15;

    public Task<AvailabilityResponse> GetAsync(AvailabilityQuery query, CancellationToken cancellationToken = default)
    {
        return GetAsync(query, null, null, null, cancellationToken);
    }

    public async Task<AvailabilityResponse> GetAsync(AvailabilityQuery query, Guid? excludeAppointmentId, int? durationMinutes, int? bufferMinutes, CancellationToken cancellationToken = default)
    {
        var branch = await branches.GetByIdAsync(query.BranchId, cancellationToken)
            ?? throw new NotFoundException("Branch not found.");

        var service = await services.GetByIdAsync(query.ServiceId, cancellationToken);
        if (service is null || service.BranchId != branch.Id || !service.IsActive)
            throw new NotFoundException("Service not found.");

        var professional = await professionals.GetByIdWithIncludesAsync(query.ProfessionalId, cancellationToken, x => x.Services);
        if (professional is null || professional.BranchId != branch.Id || !professional.IsActive)
            throw new NotFoundException("Professional not found.");
        if (professional.Services.All(x => x.Id != service.Id))
            throw new NotFoundException("Service is not enabled for the professional.");

        var duration = durationMinutes ?? service.DurationMinutes;
        var buffer = bufferMinutes ?? service.BufferMinutes;

        var dayStart = SalonTime.ToUtc(query.Date, TimeOnly.MinValue);
        var dayEnd = SalonTime.ToUtc(query.Date.AddDays(1), TimeOnly.MinValue);
        var now = timeProvider.GetUtcNow();
        if (dayEnd <= now) return Empty(query, duration, buffer);

        var schedulesForDay = await schedules.ListAsync(
            x => x.BranchId == branch.Id
                && x.DayOfWeek == query.Date.DayOfWeek
                && (x.ProfessionalId == null || x.ProfessionalId == professional.Id),
            cancellationToken);

        var branchIntervals = ToUtcIntervals(query.Date, schedulesForDay.Where(x => x.ProfessionalId is null));
        var professionalIntervals = ToUtcIntervals(query.Date, schedulesForDay.Where(x => x.ProfessionalId == professional.Id));
        var intervals = Intersect(branchIntervals, professionalIntervals);
        if (intervals.Count == 0) return Empty(query, duration, buffer);

        var blocks = new List<TimeInterval>();

        // shortcut: date filtering is in memory for time off and appointments because SQLite cannot translate DateTimeOffset comparisons; move to provider-side filters when volume grows.
        var timeOffForDay = await timeOffs.ListAsync(
            x => x.BranchId == branch.Id
                && (x.ProfessionalId == null || x.ProfessionalId == professional.Id),
            cancellationToken);
        blocks.AddRange(timeOffForDay
            .Where(x => x.StartAt < dayEnd && x.EndAt > dayStart)
            .Select(x => new TimeInterval(x.StartAt, x.EndAt)));

        var activeAppointments = await appointments.ListAsync(
            x => x.ProfessionalId == professional.Id
                && x.Status != AppointmentStatus.Cancelled
                && x.Status != AppointmentStatus.NoShow,
            cancellationToken);
        blocks.AddRange(activeAppointments
            .Where(x => x.Id != excludeAppointmentId)
            .Where(x => x.StartAt < dayEnd && x.EndAt > dayStart)
            .Select(x => new TimeInterval(x.StartAt, x.EndAt.AddMinutes(x.BufferMinutes))));

        var freeIntervals = Subtract(intervals, blocks);
        var required = TimeSpan.FromMinutes(duration + buffer);
        var starts = new List<DateTimeOffset>();

        foreach (var interval in freeIntervals)
        {
            var start = interval.Start;
            while (start + required <= interval.End)
            {
                if (start > now) starts.Add(start);
                start = start.AddMinutes(SlotStepMinutes);
            }
        }

        return new AvailabilityResponse(
            branch.Id,
            service.Id,
            professional.Id,
            query.Date,
            duration,
            buffer,
            starts.Distinct().OrderBy(x => x).ToList());
    }

    private static AvailabilityResponse Empty(AvailabilityQuery query, int duration, int buffer)
    {
        return new AvailabilityResponse(query.BranchId, query.ServiceId, query.ProfessionalId, query.Date, duration, buffer, []);
    }

    private static List<TimeInterval> ToUtcIntervals(DateOnly date, IEnumerable<Schedule> source)
    {
        return source.Select(x => new TimeInterval(SalonTime.ToUtc(date, x.StartTime), SalonTime.ToUtc(date, x.EndTime))).ToList();
    }

    private static List<TimeInterval> Intersect(IReadOnlyList<TimeInterval> first, IReadOnlyList<TimeInterval> second)
    {
        var result = new List<TimeInterval>();
        foreach (var left in first)
        {
            foreach (var right in second)
            {
                var start = left.Start > right.Start ? left.Start : right.Start;
                var end = left.End < right.End ? left.End : right.End;
                if (start < end) result.Add(new TimeInterval(start, end));
            }
        }

        return result.OrderBy(x => x.Start).ToList();
    }

    private static List<TimeInterval> Subtract(IReadOnlyList<TimeInterval> intervals, IReadOnlyList<TimeInterval> blocks)
    {
        var result = intervals.ToList();
        foreach (var block in blocks)
        {
            var next = new List<TimeInterval>();
            foreach (var interval in result)
            {
                if (block.End <= interval.Start || block.Start >= interval.End)
                {
                    next.Add(interval);
                    continue;
                }

                if (block.Start > interval.Start) next.Add(new TimeInterval(interval.Start, block.Start));
                if (block.End < interval.End) next.Add(new TimeInterval(block.End, interval.End));
            }

            result = next;
        }

        return result.Where(x => x.Start < x.End).OrderBy(x => x.Start).ToList();
    }

    private readonly record struct TimeInterval(DateTimeOffset Start, DateTimeOffset End);
}
