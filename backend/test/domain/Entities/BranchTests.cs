using PeluAR.Domain.Entities;

namespace PeluAR.Domain.Tests.Entities;

public sealed class BranchTests
{
    [Fact]
    public void Rename_TrimsName()
    {
        var branch = new Branch(Guid.NewGuid(), "Centro");

        branch.Rename("  Sucursal Norte  ");

        Assert.Equal("Sucursal Norte", branch.Name);
    }

    [Fact]
    public void Rename_RejectsEmptyName()
    {
        var branch = new Branch(Guid.NewGuid(), "Centro");

        Assert.Throws<DomainException>(() => branch.Rename("  "));
    }
}
