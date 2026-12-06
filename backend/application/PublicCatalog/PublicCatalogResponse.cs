using PeluAR.Application.Branches;
using PeluAR.Application.Professionals;
using PeluAR.Application.Services;

namespace PeluAR.Application.PublicCatalog;

public sealed record PublicCatalogResponse(
    IReadOnlyList<BranchResponse> Branches,
    IReadOnlyList<ServiceResponse> Services,
    IReadOnlyList<ProfessionalResponse> Professionals);
