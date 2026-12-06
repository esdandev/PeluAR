namespace PeluAR.Application.Professionals;

public interface IProfessionalCatalogService
{
    Task<IReadOnlyList<ProfessionalResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<ProfessionalResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProfessionalResponse> CreateAsync(CreateProfessionalRequest request, CancellationToken cancellationToken = default);
    Task<ProfessionalResponse> UpdateAsync(Guid id, UpdateProfessionalRequest request, CancellationToken cancellationToken = default);
}
