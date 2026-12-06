using PeluAR.Application.Branches;
using PeluAR.Application.Common;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.Branches;

public sealed class BranchServiceTests
{
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    [Fact]
    public async Task ListAsync_ReturnsOnlyCurrentTenantBranches()
    {
        _branches.Items.Add(new Branch(_tenantId, "Centro"));
        _branches.Items.Add(new Branch(_tenantId, "Norte"));
        _branches.Items.Add(new Branch(Guid.NewGuid(), "Otra"));
        var service = CreateService();

        var result = await service.ListAsync();

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, x => x.Name == "Otra");
    }

    [Fact]
    public async Task CreateAsync_AddsBranchForCurrentTenant()
    {
        var service = CreateService();

        var response = await service.CreateAsync(new CreateBranchRequest("  Centro  "));

        Assert.Equal("Centro", response.Name);
        Assert.Single(_branches.Items);
        Assert.Equal(_tenantId, _branches.Items[0].TenantId);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var branch = new Branch(Guid.NewGuid(), "Otra");
        _branches.Items.Add(branch);
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.UpdateAsync(branch.Id, new UpdateBranchRequest("Nueva")));
    }

    [Fact]
    public async Task UpdateAsync_RenamesBranchAndSaves()
    {
        var branch = new Branch(_tenantId, "Centro");
        _branches.Items.Add(branch);
        var service = CreateService();

        var response = await service.UpdateAsync(branch.Id, new UpdateBranchRequest("  Norte  "));

        Assert.Equal("Norte", response.Name);
        Assert.Equal("Norte", branch.Name);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    private BranchService CreateService()
    {
        return new BranchService(_branches, _unitOfWork, new FakeCurrentTenant(_tenantId));
    }
}
