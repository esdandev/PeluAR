using PeluAR.Application.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Branches;

public sealed class BranchService(IRepository<Branch> branches, IUnitOfWork unitOfWork, ICurrentTenant currentTenant) : IBranchService
{
    public async Task<IReadOnlyList<BranchResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = await branches.ListAsync(x => x.TenantId == currentTenant.TenantId, cancellationToken);
        return result.OrderBy(x => x.Name).Select(x => new BranchResponse(x.Id, x.Name)).ToList();
    }

    public async Task<BranchResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var branch = await GetOwnedBranchAsync(id, cancellationToken);
        return new BranchResponse(branch.Id, branch.Name);
    }

    public async Task<BranchResponse> CreateAsync(CreateBranchRequest request, CancellationToken cancellationToken = default)
    {
        var branch = new Branch(currentTenant.TenantId, request.Name);
        await branches.AddAsync(branch, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new BranchResponse(branch.Id, branch.Name);
    }

    public async Task<BranchResponse> UpdateAsync(Guid id, UpdateBranchRequest request, CancellationToken cancellationToken = default)
    {
        var branch = await GetOwnedBranchAsync(id, cancellationToken);
        branch.Rename(request.Name);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new BranchResponse(branch.Id, branch.Name);
    }

    private async Task<Branch> GetOwnedBranchAsync(Guid id, CancellationToken cancellationToken)
    {
        var branch = await branches.GetByIdAsync(id, cancellationToken);
        if (branch is null || branch.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Branch not found.");
        return branch;
    }
}
