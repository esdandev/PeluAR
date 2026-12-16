using PeluAR.Application.Common;
using PeluAR.Application.Tests.Common;
using PeluAR.Application.TimeOffs;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.TimeOffs;

public sealed class TimeOffServiceTests
{
    private readonly InMemoryRepository<TimeOff> _timeOffs = new(x => x.Id);
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly InMemoryRepository<Professional> _professionals = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    [Fact]
    public async Task CreateAsync_AddsTimeOffAndNormalizesUtc()
    {
        var branch = new Branch(_tenantId, "Centro");
        var professional = new Professional(branch.Id, "Ana");
        _branches.Items.Add(branch);
        _professionals.Items.Add(professional);
        var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.FromHours(-3));
        var service = CreateService();

        var response = await service.CreateAsync(new CreateTimeOffRequest(branch.Id, professional.Id, start, start.AddHours(2), "  Vacaciones  "));

        Assert.Equal(start.ToUniversalTime(), response.StartAt);
        Assert.Equal(TimeSpan.Zero, response.StartAt.Offset);
        Assert.Equal("Vacaciones", response.Reason);
        Assert.Single(_timeOffs.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreateAsync_OverlappingTimeOff_ThrowsConflict()
    {
        var branch = new Branch(_tenantId, "Centro");
        _branches.Items.Add(branch);
        var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);
        _timeOffs.Items.Add(new TimeOff(branch.Id, null, start, start.AddHours(2), "Feriado"));
        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new CreateTimeOffRequest(branch.Id, null, start.AddHours(1), start.AddHours(3), null)));
    }

    [Fact]
    public async Task CreateAsync_BranchWideHolidayDoesNotOverlapProfessionalTimeOff()
    {
        var branch = new Branch(_tenantId, "Centro");
        var professional = new Professional(branch.Id, "Ana");
        var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);
        _branches.Items.Add(branch);
        _professionals.Items.Add(professional);
        _timeOffs.Items.Add(new TimeOff(branch.Id, professional.Id, start, start.AddHours(2), "Turno médico"));
        var service = CreateService();

        var response = await service.CreateAsync(new CreateTimeOffRequest(branch.Id, null, start, start.AddHours(8), "Feriado"));

        Assert.Null(response.ProfessionalId);
        Assert.Equal(2, _timeOffs.Items.Count);
    }

    [Fact]
    public async Task ListAsync_ReturnsOnlyTenantTimeOff()
    {
        var ownBranch = new Branch(_tenantId, "Centro");
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);
        _branches.Items.Add(ownBranch);
        _branches.Items.Add(otherBranch);
        _timeOffs.Items.Add(new TimeOff(ownBranch.Id, null, start, start.AddHours(2), "Propio"));
        _timeOffs.Items.Add(new TimeOff(otherBranch.Id, null, start, start.AddHours(2), "Ajeno"));
        var service = CreateService();

        var result = await service.ListAsync(new TimeOffListQuery(null, null, null, null));

        Assert.Single(result);
        Assert.Equal("Propio", result[0].Reason);
    }

    [Fact]
    public async Task DeleteAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);
        var foreignTimeOff = new TimeOff(otherBranch.Id, null, start, start.AddHours(2), "Ajeno");
        _branches.Items.Add(otherBranch);
        _timeOffs.Items.Add(foreignTimeOff);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteAsync(foreignTimeOff.Id));
    }

    private TimeOffService CreateService()
    {
        return new TimeOffService(_timeOffs, _branches, _professionals, _unitOfWork, new FakeCurrentTenant(_tenantId));
    }
}
