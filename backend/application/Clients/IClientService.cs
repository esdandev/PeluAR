namespace PeluAR.Application.Clients;

public interface IClientService
{
    Task<IReadOnlyList<ClientSummary>> SearchAsync(ClientListQuery query, CancellationToken cancellationToken = default);
    Task<ClientDetailResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ClientDetailResponse> UpdateAsync(Guid id, UpdateClientRequest request, CancellationToken cancellationToken = default);
}
