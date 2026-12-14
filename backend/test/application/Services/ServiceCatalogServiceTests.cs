using PeluAR.Application.Common;
using PeluAR.Application.Services;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.Services;

public sealed class ServiceCatalogServiceTests
{
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly InMemoryRepository<Service> _services = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    [Fact]
    public async Task ListAsync_ReturnsOnlyServicesFromTenantBranches()
    {
        var ownBranch = new Branch(_tenantId, "Centro");
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        _branches.Items.Add(ownBranch);
        _branches.Items.Add(otherBranch);
        _services.Items.Add(new Service(ownBranch.Id, "Corte", 30, 5, 1500m));
        _services.Items.Add(new Service(ownBranch.Id, "Barba", 20, 0, 800m));
        _services.Items.Add(new Service(otherBranch.Id, "Corte", 30, 5, 1500m));
        var service = CreateService();

        var result = await service.ListAsync();

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, x => x.BranchId == otherBranch.Id);
    }

    [Fact]
    public async Task CreateAsync_WithForeignBranch_ThrowsNotFound()
    {
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        _branches.Items.Add(otherBranch);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CreateAsync(new CreateServiceRequest(otherBranch.Id, "Corte", 30, 5, 1500m)));
    }

    [Fact]
    public async Task CreateAsync_AddsServiceAndSaves()
    {
        var branch = new Branch(_tenantId, "Centro");
        _branches.Items.Add(branch);
        var service = CreateService();

        var response = await service.CreateAsync(new CreateServiceRequest(branch.Id, "  Corte  ", 30, 5, 1500m));

        Assert.Equal("Corte", response.Name);
        Assert.Equal(branch.Id, response.BranchId);
        Assert.True(response.IsActive);
        Assert.Single(_services.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        var foreignService = new Service(otherBranch.Id, "Corte", 30, 5, 1500m);
        _branches.Items.Add(otherBranch);
        _services.Items.Add(foreignService);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateAsync(foreignService.Id, new UpdateServiceRequest("Corte", 30, 5, 1500m, true)));
    }

    [Fact]
    public async Task UpdateAsync_UpdatesDetailsAndStatus()
    {
        var branch = new Branch(_tenantId, "Centro");
        var existing = new Service(branch.Id, "Corte", 30, 5, 1500m);
        _branches.Items.Add(branch);
        _services.Items.Add(existing);
        var service = CreateService();

        var response = await service.UpdateAsync(existing.Id, new UpdateServiceRequest("  Corte premium  ", 45, 10, 2000m, false));

        Assert.Equal("Corte premium", response.Name);
        Assert.Equal(45, response.DurationMinutes);
        Assert.Equal(10, response.BufferMinutes);
        Assert.Equal(2000m, response.Price);
        Assert.False(response.IsActive);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdatePhotoAsync_SetsPhotoUrl()
    {
        var branch = new Branch(_tenantId, "Centro");
        var existing = new Service(branch.Id, "Corte", 30, 5, 1500m);
        _branches.Items.Add(branch);
        _services.Items.Add(existing);

        var response = await CreateService().UpdatePhotoAsync(existing.Id, $"/uploads/services/{existing.Id}.jpg");

        Assert.Equal($"/uploads/services/{existing.Id}.jpg", response.PhotoUrl);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    private ServiceCatalogService CreateService()
    {
        return new ServiceCatalogService(_services, _branches, _unitOfWork, new FakeCurrentTenant(_tenantId));
    }
}
