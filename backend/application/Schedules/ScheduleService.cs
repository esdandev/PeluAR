using PeluAR.Application.Common;
using PeluAR.Domain;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Schedules;

public sealed class ScheduleService(IRepository<Schedule> schedules, IRepository<Branch> branches, IRepository<Professional> professionals, IUnitOfWork unitOfWork, ICurrentTenant currentTenant) : IScheduleService
{
    public async Task<IReadOnlyList<ScheduleResponse>> ListAsync(Guid? branchId, Guid? professionalId, CancellationToken cancellationToken = default)
    {
        var branchIds = await GetTenantBranchIdsAsync(cancellationToken);
        if (branchIds.Count == 0) return [];

        var result = await schedules.ListAsync(
            x => branchIds.Contains(x.BranchId)
                && (branchId == null || x.BranchId == branchId)
                && (professionalId == null || x.ProfessionalId == professionalId),
            cancellationToken);

        return result.OrderBy(x => x.DayOfWeek).ThenBy(x => x.StartTime).Select(Map).ToList();
    }

    public async Task<ScheduleResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var schedule = await schedules.GetByIdAsync(id, cancellationToken);
        if (schedule is null || !await IsTenantBranchAsync(schedule.BranchId, cancellationToken))
            throw new NotFoundException("Schedule not found.");

        return Map(schedule);
    }

    public async Task<ScheduleResponse> CreateAsync(CreateScheduleRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureBranchOwnedAsync(request.BranchId, cancellationToken);
        await EnsureProfessionalBelongsToBranchAsync(request.ProfessionalId, request.BranchId, cancellationToken);

        if (!Enum.TryParse<DayOfWeek>(request.DayOfWeek, true, out var dayOfWeek)
            || !string.Equals(dayOfWeek.ToString(), request.DayOfWeek?.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new DomainException("DayOfWeek is invalid.");

        var existing = await schedules.ListAsync(
            x => x.BranchId == request.BranchId && x.ProfessionalId == request.ProfessionalId && x.DayOfWeek == dayOfWeek,
            cancellationToken);
        if (existing.Any(x => x.StartTime < request.EndTime && request.StartTime < x.EndTime))
            throw new ConflictException("Schedule overlaps an existing schedule.");

        var schedule = new Schedule(request.BranchId, request.ProfessionalId, dayOfWeek, request.StartTime, request.EndTime);
        await schedules.AddAsync(schedule, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(schedule);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var schedule = await schedules.GetByIdAsync(id, cancellationToken);
        if (schedule is null || !await IsTenantBranchAsync(schedule.BranchId, cancellationToken))
            throw new NotFoundException("Schedule not found.");

        schedules.Remove(schedule);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<List<Guid>> GetTenantBranchIdsAsync(CancellationToken cancellationToken)
    {
        var result = await branches.ListAsync(x => x.TenantId == currentTenant.TenantId, cancellationToken);
        return result.Select(x => x.Id).ToList();
    }

    private async Task EnsureBranchOwnedAsync(Guid branchId, CancellationToken cancellationToken)
    {
        if (!await IsTenantBranchAsync(branchId, cancellationToken))
            throw new NotFoundException("Branch not found.");
    }

    private async Task<bool> IsTenantBranchAsync(Guid branchId, CancellationToken cancellationToken)
    {
        var branch = await branches.GetByIdAsync(branchId, cancellationToken);
        return branch is not null && branch.TenantId == currentTenant.TenantId;
    }

    private async Task EnsureProfessionalBelongsToBranchAsync(Guid? professionalId, Guid branchId, CancellationToken cancellationToken)
    {
        if (professionalId is null) return;

        var professional = await professionals.GetByIdAsync(professionalId.Value, cancellationToken);
        if (professional is null || professional.BranchId != branchId)
            throw new NotFoundException("Professional not found.");
    }

    private static ScheduleResponse Map(Schedule schedule)
    {
        return new ScheduleResponse(schedule.Id, schedule.BranchId, schedule.ProfessionalId, schedule.DayOfWeek.ToString(), schedule.StartTime, schedule.EndTime);
    }
}
