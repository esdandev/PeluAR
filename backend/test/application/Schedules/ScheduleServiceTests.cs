using PeluAR.Application.Common;
using PeluAR.Application.Schedules;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.Schedules;

public sealed class ScheduleServiceTests
{
    private readonly InMemoryRepository<Schedule> _schedules = new(x => x.Id);
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly InMemoryRepository<Professional> _professionals = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    [Fact]
    public async Task CreateAsync_AddsSchedule()
    {
        var branch = new Branch(_tenantId, "Centro");
        _branches.Items.Add(branch);
        var service = CreateService();

        var response = await service.CreateAsync(new CreateScheduleRequest(branch.Id, null, "Monday", new TimeOnly(9, 0), new TimeOnly(18, 0)));

        Assert.Equal("Monday", response.DayOfWeek);
        Assert.Equal(new TimeOnly(9, 0), response.StartTime);
        Assert.Equal(new TimeOnly(18, 0), response.EndTime);
        Assert.Single(_schedules.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreateAsync_OverlappingSchedule_ThrowsConflict()
    {
        var branch = new Branch(_tenantId, "Centro");
        _branches.Items.Add(branch);
        _schedules.Items.Add(new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));
        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new CreateScheduleRequest(branch.Id, null, "Monday", new TimeOnly(11, 0), new TimeOnly(13, 0))));
    }

    [Fact]
    public async Task CreateAsync_BoundaryWithoutOverlap_IsAllowed()
    {
        var branch = new Branch(_tenantId, "Centro");
        _branches.Items.Add(branch);
        _schedules.Items.Add(new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(10, 0)));
        var service = CreateService();

        var response = await service.CreateAsync(new CreateScheduleRequest(branch.Id, null, "Monday", new TimeOnly(10, 0), new TimeOnly(11, 0)));

        Assert.Equal(new TimeOnly(10, 0), response.StartTime);
        Assert.Equal(2, _schedules.Items.Count);
    }

    [Theory]
    [InlineData("7")]
    [InlineData("Monday,Tuesday")]
    [InlineData("Funday")]
    public async Task CreateAsync_WithInvalidDayName_ThrowsDomainException(string dayOfWeek)
    {
        var branch = new Branch(_tenantId, "Centro");
        _branches.Items.Add(branch);
        var service = CreateService();

        await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateAsync(new CreateScheduleRequest(branch.Id, null, dayOfWeek, new TimeOnly(9, 0), new TimeOnly(12, 0))));
    }

    [Fact]
    public async Task CreateAsync_WithProfessionalFromAnotherBranch_ThrowsNotFound()
    {
        var branch = new Branch(_tenantId, "Centro");
        var otherBranch = new Branch(_tenantId, "Norte");
        var foreignProfessional = new Professional(otherBranch.Id, "Beto");
        _branches.Items.Add(branch);
        _branches.Items.Add(otherBranch);
        _professionals.Items.Add(foreignProfessional);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CreateAsync(new CreateScheduleRequest(branch.Id, foreignProfessional.Id, "Monday", new TimeOnly(9, 0), new TimeOnly(12, 0))));
    }

    [Fact]
    public async Task ListAsync_ReturnsOnlyTenantSchedules()
    {
        var ownBranch = new Branch(_tenantId, "Centro");
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        _branches.Items.Add(ownBranch);
        _branches.Items.Add(otherBranch);
        _schedules.Items.Add(new Schedule(ownBranch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)));
        _schedules.Items.Add(new Schedule(otherBranch.Id, null, DayOfWeek.Tuesday, new TimeOnly(9, 0), new TimeOnly(12, 0)));
        var service = CreateService();

        var result = await service.ListAsync(null, null);

        Assert.Single(result);
        Assert.Equal(ownBranch.Id, result[0].BranchId);
    }

    [Fact]
    public async Task DeleteAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        var foreignSchedule = new Schedule(otherBranch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0));
        _branches.Items.Add(otherBranch);
        _schedules.Items.Add(foreignSchedule);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteAsync(foreignSchedule.Id));
    }

    private ScheduleService CreateService()
    {
        return new ScheduleService(_schedules, _branches, _professionals, _unitOfWork, new FakeCurrentTenant(_tenantId));
    }
}
