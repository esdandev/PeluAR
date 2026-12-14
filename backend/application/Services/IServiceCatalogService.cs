namespace PeluAR.Application.Services;

public interface IServiceCatalogService
{
    Task<IReadOnlyList<ServiceResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<ServiceResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResponse> CreateAsync(CreateServiceRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResponse> UpdateAsync(Guid id, UpdateServiceRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResponse> UpdatePhotoAsync(Guid id, string? photoUrl, CancellationToken cancellationToken = default);
}
