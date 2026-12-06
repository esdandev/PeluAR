namespace PeluAR.Application.TimeOffs;

public interface ITimeOffService
{
    Task<IReadOnlyList<TimeOffResponse>> ListAsync(Guid? branchId, Guid? professionalId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken cancellationToken = default);
    Task<TimeOffResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TimeOffResponse> CreateAsync(CreateTimeOffRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
