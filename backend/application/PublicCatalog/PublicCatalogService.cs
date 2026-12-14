using PeluAR.Application.Branches;
using PeluAR.Application.Common;
using PeluAR.Application.Professionals;
using PeluAR.Application.Services;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.PublicCatalog;

public sealed class PublicCatalogService(
    IRepository<Branch> branches,
    IRepository<Service> services,
    IRepository<Professional> professionals,
    IRepository<AdminUser> admins) : IPublicCatalogService
{
    public async Task<PublicCatalogResponse> GetAsync(CancellationToken cancellationToken = default)
    {
        // shortcut: the first admin defines the public salon; add a tenant slug when multi-salon onboarding exists.
        var admin = (await admins.ListAsync(cancellationToken: cancellationToken)).FirstOrDefault()
            ?? throw new NotFoundException("Public catalog is not configured.");

        var branchList = await branches.ListAsync(x => x.TenantId == admin.TenantId, cancellationToken);
        var branchIds = branchList.Select(x => x.Id).ToHashSet();

        var serviceList = await services.ListAsync(
            x => branchIds.Contains(x.BranchId) && x.IsActive,
            cancellationToken);

        var professionalList = await professionals.ListAsync(
            x => branchIds.Contains(x.BranchId) && x.IsActive,
            cancellationToken,
            x => x.Services);

        return new PublicCatalogResponse(
            branchList.OrderBy(x => x.Name).Select(x => new BranchResponse(x.Id, x.Name)).ToList(),
            serviceList.OrderBy(x => x.Name).Select(x => new ServiceResponse(
                x.Id, x.BranchId, x.Name, x.DurationMinutes, x.BufferMinutes, x.Price, x.IsActive, x.PhotoUrl)).ToList(),
            professionalList.OrderBy(x => x.FullName).Select(x => new ProfessionalResponse(
                x.Id, x.BranchId, x.FullName, x.IsActive, x.Services.Select(service => service.Id).OrderBy(id => id).ToList())).ToList());
    }
}
