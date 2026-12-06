using PeluAR.Application.PublicCatalog;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.PublicCatalog;

public sealed class PublicCatalogServiceTests
{
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly InMemoryRepository<Service> _services = new(x => x.Id);
    private readonly InMemoryRepository<Professional> _professionals = new(x => x.Id);
    private readonly InMemoryRepository<AdminUser> _admins = new(x => x.Id);

    [Fact]
    public async Task GetAsync_ReturnsOnlyActiveServicesAndProfessionals()
    {
        var tenantId = Guid.NewGuid();
        var branch = new Branch(tenantId, "Centro");
        var foreignBranch = new Branch(Guid.NewGuid(), "Otra");
        var activeService = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var inactiveService = new Service(branch.Id, "Color", 60, 5, 3000m);
        inactiveService.UpdateDetails("Color", 60, 5, 3000m, false);
        var activeProfessional = new Professional(branch.Id, "Ana");
        activeProfessional.SetServices([activeService]);
        var inactiveProfessional = new Professional(branch.Id, "Beto");
        inactiveProfessional.SetServices([activeService]);
        inactiveProfessional.UpdateDetails("Beto", false, [activeService]);
        _branches.Items.AddRange([branch, foreignBranch]);
        _services.Items.AddRange([activeService, inactiveService]);
        _professionals.Items.AddRange([activeProfessional, inactiveProfessional]);
        _admins.Items.Add(new AdminUser(tenantId, "admin@peluar.local", "hash"));

        var response = await new PublicCatalogService(_branches, _services, _professionals, _admins).GetAsync();

        Assert.Equal(branch.Id, Assert.Single(response.Branches).Id);
        Assert.Equal(activeService.Id, Assert.Single(response.Services).Id);
        Assert.Equal(activeProfessional.Id, Assert.Single(response.Professionals).Id);
        Assert.Equal([activeService.Id], response.Professionals[0].ServiceIds);
    }
}
