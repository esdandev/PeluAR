using PeluAR.Domain.Entities;

namespace PeluAR.Domain.Tests.Entities;

public sealed class ProfessionalTests
{
    [Fact]
    public void SetServices_DeduplicatesByServiceId()
    {
        var branchId = Guid.NewGuid();
        var service = new Service(branchId, "Corte", 30, 5, 1500m);
        var professional = new Professional(branchId, "Ana");

        professional.SetServices([service, service]);

        Assert.Single(professional.Services);
    }

    [Fact]
    public void SetServices_RejectsServiceFromAnotherBranch()
    {
        var branchId = Guid.NewGuid();
        var foreignService = new Service(Guid.NewGuid(), "Corte", 30, 5, 1500m);
        var professional = new Professional(branchId, "Ana");

        Assert.Throws<DomainException>(() => professional.SetServices([foreignService]));
    }

    [Fact]
    public void UpdateDetails_UpdatesNameStatusAndServices()
    {
        var branchId = Guid.NewGuid();
        var oldService = new Service(branchId, "Corte", 30, 5, 1500m);
        var newService = new Service(branchId, "Barba", 20, 0, 800m);
        var professional = new Professional(branchId, "Ana");
        professional.SetServices([oldService]);

        professional.UpdateDetails("  Ana Perez  ", false, [newService]);

        Assert.Equal("Ana Perez", professional.FullName);
        Assert.False(professional.IsActive);
        Assert.Equal(newService.Id, Assert.Single(professional.Services).Id);
    }
}
