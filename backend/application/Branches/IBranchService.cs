namespace PeluAR.Application.Branches;

public interface IBranchService
{
    Task<IReadOnlyList<BranchResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<BranchResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BranchResponse> CreateAsync(CreateBranchRequest request, CancellationToken cancellationToken = default);
    Task<BranchResponse> UpdateAsync(Guid id, UpdateBranchRequest request, CancellationToken cancellationToken = default);
}
