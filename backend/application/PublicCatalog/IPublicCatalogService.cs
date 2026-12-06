namespace PeluAR.Application.PublicCatalog;

public interface IPublicCatalogService
{
    Task<PublicCatalogResponse> GetAsync(CancellationToken cancellationToken = default);
}
