using PeluAR.Application.Availability;
using PeluAR.Application.Common;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Tests.Availability;

public sealed class AvailabilityServiceTests
{
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly InMemoryRepository<Service> _services = new(x => x.Id);
    private readonly InMemoryRepository<Professional> _professionals = new(x => x.Id);
    private readonly InMemoryRepository<Schedule> _schedules = new(x => x.Id);
    private readonly InMemoryRepository<TimeOff> _timeOffs = new(x => x.Id);
    private readonly InMemoryRepository<Appointment> _appointments = new(x => x.Id);
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly DateOnly _date = new(2026, 12, 14);
    private readonly TestHolidays _holidays = new();

    [Theory]
    [InlineData("inamovible")]
    [InlineData("trasladable")]
    [InlineData("nuevo-tipo")]
    public async Task GetAsync_NationalHoliday_ReturnsNoTimes(string type)
    {
        var (branch, service, professional) = Seed();
        _schedules.Items.Add(new Schedule(branch.Id, professional.Id, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));
        _holidays.Items.Add(new Holiday(_date, "Feriado", type));
        var response = await CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date));
        Assert.Empty(response.StartTimes);
    }

    [Fact]
    public async Task GetAsync_HolidayProviderFails_DoesNotOfferTimes()
    {
        var (branch, service, professional) = Seed();
        _holidays.Fail = true;
        await Assert.ThrowsAsync<HolidayProviderException>(() => CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date)));
    }

    [Fact]
    public async Task GetAsync_WithoutSchedules_ReturnsEmpty()
    {
        var (branch, service, professional) = Seed();

        var response = await CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date));

        Assert.Empty(response.StartTimes);
    }

    [Fact]
    public async Task GetAsync_UsesProfessionalScheduleWithoutBranchSchedule()
    {
        var (branch, service, professional) = Seed();
        _schedules.Items.Add(new Schedule(branch.Id, professional.Id, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));

        var response = await CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date));

        Assert.Equal(10, response.StartTimes.Count);
        Assert.Equal(Utc(12, 0), response.StartTimes[0]);
        Assert.Equal(Utc(14, 15), response.StartTimes[^1]);
    }

    [Fact]
    public async Task GetAsync_BranchScheduleDoesNotLimitProfessionalSchedule()
    {
        var (branch, service, professional) = Seed();
        _schedules.Items.Add(new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(10, 0), new TimeOnly(11, 0)));
        _schedules.Items.Add(new Schedule(branch.Id, professional.Id, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));

        var response = await CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date));

        Assert.Equal(10, response.StartTimes.Count);
        Assert.Equal(Utc(12, 0), response.StartTimes[0]);
        Assert.Equal(Utc(14, 15), response.StartTimes[^1]);
    }

    [Fact]
    public async Task GetAsync_BlocksExistingAppointmentIncludingBuffer()
    {
        var (branch, service, professional) = Seed();
        _schedules.Items.Add(new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0)));
        _schedules.Items.Add(new Schedule(branch.Id, professional.Id, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));
        _appointments.Items.Add(new Appointment(
            branch.Id, Guid.NewGuid(), service.Id, professional.Id,
            Utc(13, 0), 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 10));

        var response = await CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date));

        Assert.Contains(Utc(12, 0), response.StartTimes);
        Assert.Contains(Utc(12, 15), response.StartTimes);
        Assert.DoesNotContain(Utc(12, 30), response.StartTimes);
        Assert.DoesNotContain(Utc(13, 0), response.StartTimes);
        Assert.Contains(Utc(13, 40), response.StartTimes);
    }

    [Fact]
    public async Task GetAsync_BlocksTimeOff()
    {
        var (branch, service, professional) = Seed();
        _schedules.Items.Add(new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0)));
        _schedules.Items.Add(new Schedule(branch.Id, professional.Id, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));
        _timeOffs.Items.Add(new TimeOff(branch.Id, null, Utc(13, 0), Utc(14, 0), "Feriado"));

        var response = await CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date));

        Assert.Contains(Utc(12, 0), response.StartTimes);
        Assert.DoesNotContain(Utc(13, 0), response.StartTimes);
        Assert.Contains(Utc(14, 0), response.StartTimes);
    }

    [Fact]
    public async Task GetAsync_ForPastDate_ReturnsEmpty()
    {
        var (branch, service, professional) = Seed();
        _schedules.Items.Add(new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0)));
        _schedules.Items.Add(new Schedule(branch.Id, professional.Id, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));

        var response = await CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, new DateOnly(2026, 12, 7)));

        Assert.Empty(response.StartTimes);
    }

    [Fact]
    public async Task GetAsync_ForToday_ExcludesPastStarts()
    {
        var (branch, service, professional) = Seed();
        var today = new DateOnly(2026, 12, 10);
        _schedules.Items.Add(new Schedule(branch.Id, null, DayOfWeek.Thursday, new TimeOnly(9, 0), new TimeOnly(18, 0)));
        _schedules.Items.Add(new Schedule(branch.Id, professional.Id, DayOfWeek.Thursday, new TimeOnly(9, 0), new TimeOnly(12, 0)));
        var now = new DateTimeOffset(2026, 12, 10, 13, 0, 0, TimeSpan.Zero);

        var response = await CreateService(now).GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, today));

        Assert.Equal(new DateTimeOffset(2026, 12, 10, 13, 15, 0, TimeSpan.Zero), response.StartTimes[0]);
    }

    [Fact]
    public async Task GetAsync_WithInactiveService_ThrowsNotFound()
    {
        var (branch, service, professional) = Seed();
        service.UpdateDetails(service.Name, service.DurationMinutes, service.BufferMinutes, service.Price, false);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date)));
    }

    [Fact]
    public async Task GetAsync_WhenServiceIsNotEnabledForProfessional_ThrowsNotFound()
    {
        var (branch, service, professional) = Seed();
        professional.SetServices([]);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService().GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, _date)));
    }

    private (Branch Branch, Service Service, Professional Professional) Seed()
    {
        var branch = new Branch(_tenantId, "Centro");
        var service = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var professional = new Professional(branch.Id, "Ana");
        professional.SetServices([service]);
        _branches.Items.Add(branch);
        _services.Items.Add(service);
        _professionals.Items.Add(professional);
        return (branch, service, professional);
    }

    private AvailabilityService CreateService(DateTimeOffset? now = null)
    {
        var clock = now ?? new DateTimeOffset(2026, 12, 10, 0, 0, 0, TimeSpan.Zero);
        return new AvailabilityService(
            _branches,
            _services,
            _professionals,
            _schedules,
            _timeOffs,
            _appointments,
            new FixedTimeProvider(clock), _holidays);
    }

    private DateTimeOffset Utc(int hour, int minute)
    {
        return new DateTimeOffset(_date.Year, _date.Month, _date.Day, hour, minute, 0, TimeSpan.Zero);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }

    private sealed class TestHolidays : IHolidayProvider
    {
        public List<Holiday> Items { get; } = [];
        public bool Fail { get; set; }
        public Task<IReadOnlyList<Holiday>> GetAsync(int year, CancellationToken cancellationToken = default) => Fail ? throw new HolidayProviderException(new Exception()) : Task.FromResult<IReadOnlyList<Holiday>>(Items);
    }
}
