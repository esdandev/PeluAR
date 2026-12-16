namespace PeluAR.Application.TimeOffs;

public interface ITimeOffService
{
    Task<IReadOnlyList<TimeOffResponse>> ListAsync(TimeOffListQuery query, CancellationToken cancellationToken = default);
    Task<TimeOffResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TimeOffResponse> CreateAsync(CreateTimeOffRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
