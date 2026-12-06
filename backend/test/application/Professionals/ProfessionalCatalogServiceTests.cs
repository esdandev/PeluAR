using PeluAR.Application.Common;
using PeluAR.Application.Professionals;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.Professionals;

public sealed class ProfessionalCatalogServiceTests
{
    private readonly InMemoryRepository<Professional> _professionals = new(x => x.Id);
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly InMemoryRepository<Service> _services = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    [Fact]
    public async Task ListAsync_ReturnsOnlyTenantProfessionals()
    {
        var ownBranch = new Branch(_tenantId, "Centro");
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        _branches.Items.Add(ownBranch);
        _branches.Items.Add(otherBranch);
        _professionals.Items.Add(new Professional(ownBranch.Id, "Ana"));
        _professionals.Items.Add(new Professional(otherBranch.Id, "Beto"));
        var service = CreateService();

        var result = await service.ListAsync();

        Assert.Single(result);
        Assert.Equal("Ana", result[0].FullName);
    }

    [Fact]
    public async Task CreateAsync_WithForeignBranch_ThrowsNotFound()
    {
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        _branches.Items.Add(otherBranch);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CreateAsync(new CreateProfessionalRequest(otherBranch.Id, "Ana", [])));
    }

    [Fact]
    public async Task CreateAsync_WithServiceFromAnotherBranch_ThrowsConflict()
    {
        var branch = new Branch(_tenantId, "Centro");
        var otherBranch = new Branch(_tenantId, "Norte");
        var foreignService = new Service(otherBranch.Id, "Corte", 30, 5, 1500m);
        _branches.Items.Add(branch);
        _branches.Items.Add(otherBranch);
        _services.Items.Add(foreignService);
        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new CreateProfessionalRequest(branch.Id, "Ana", [foreignService.Id])));
    }

    [Fact]
    public async Task CreateAsync_AddsProfessionalWithServicesAndSaves()
    {
        var branch = new Branch(_tenantId, "Centro");
        var selectedService = new Service(branch.Id, "Corte", 30, 5, 1500m);
        _branches.Items.Add(branch);
        _services.Items.Add(selectedService);
        var service = CreateService();

        var response = await service.CreateAsync(new CreateProfessionalRequest(branch.Id, "  Ana  ", [selectedService.Id]));

        Assert.Equal("Ana", response.FullName);
        Assert.True(response.IsActive);
        Assert.Equal(selectedService.Id, Assert.Single(response.ServiceIds));
        Assert.Single(_professionals.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var otherBranch = new Branch(Guid.NewGuid(), "Otra");
        var foreignProfessional = new Professional(otherBranch.Id, "Beto");
        _branches.Items.Add(otherBranch);
        _professionals.Items.Add(foreignProfessional);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateAsync(foreignProfessional.Id, new UpdateProfessionalRequest("Beto", true, [])));
    }

    [Fact]
    public async Task UpdateAsync_ReplacesServicesAndStatus()
    {
        var branch = new Branch(_tenantId, "Centro");
        var oldService = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var newService = new Service(branch.Id, "Barba", 20, 0, 800m);
        var professional = new Professional(branch.Id, "Ana");
        professional.SetServices([oldService]);
        _branches.Items.Add(branch);
        _services.Items.Add(oldService);
        _services.Items.Add(newService);
        _professionals.Items.Add(professional);
        var service = CreateService();

        var response = await service.UpdateAsync(professional.Id, new UpdateProfessionalRequest("  Ana Perez  ", false, [newService.Id]));

        Assert.Equal("Ana Perez", response.FullName);
        Assert.False(response.IsActive);
        Assert.Equal(newService.Id, Assert.Single(response.ServiceIds));
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    private ProfessionalCatalogService CreateService()
    {
        return new ProfessionalCatalogService(_professionals, _branches, _services, _unitOfWork, new FakeCurrentTenant(_tenantId));
    }
}
