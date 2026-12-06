using PeluAR.Application.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Professionals;

public sealed class ProfessionalCatalogService(IRepository<Professional> professionals, IRepository<Branch> branches, IRepository<Service> services, IUnitOfWork unitOfWork, ICurrentTenant currentTenant) : IProfessionalCatalogService
{
    public async Task<IReadOnlyList<ProfessionalResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var branchIds = (await branches.ListAsync(x => x.TenantId == currentTenant.TenantId, cancellationToken))
            .Select(x => x.Id)
            .ToList();
        if (branchIds.Count == 0) return [];

        var result = await professionals.ListAsync(x => branchIds.Contains(x.BranchId), cancellationToken, x => x.Services);
        return result.OrderBy(x => x.FullName).Select(Map).ToList();
    }

    public async Task<ProfessionalResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await professionals.ListAsync(x => x.Id == id, cancellationToken, x => x.Services);
        var professional = result.SingleOrDefault();
        if (professional is null || !await IsTenantBranchAsync(professional.BranchId, cancellationToken))
            throw new NotFoundException("Professional not found.");

        return Map(professional);
    }

    public async Task<ProfessionalResponse> CreateAsync(CreateProfessionalRequest request, CancellationToken cancellationToken = default)
    {
        var branch = await branches.GetByIdAsync(request.BranchId, cancellationToken);
        if (branch is null || branch.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Branch not found.");

        var selectedServices = await LoadServicesAsync(branch.Id, request.ServiceIds, cancellationToken);
        var professional = new Professional(branch.Id, request.FullName);
        professional.SetServices(selectedServices);

        await professionals.AddAsync(professional, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(professional);
    }

    public async Task<ProfessionalResponse> UpdateAsync(Guid id, UpdateProfessionalRequest request, CancellationToken cancellationToken = default)
    {
        var professional = await professionals.GetByIdWithIncludesAsync(id, cancellationToken, x => x.Services);
        if (professional is null || !await IsTenantBranchAsync(professional.BranchId, cancellationToken))
            throw new NotFoundException("Professional not found.");

        var selectedServices = await LoadServicesAsync(professional.BranchId, request.ServiceIds, cancellationToken);
        professional.UpdateDetails(request.FullName, request.IsActive, selectedServices);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(professional);
    }

    private async Task<bool> IsTenantBranchAsync(Guid branchId, CancellationToken cancellationToken)
    {
        var branch = await branches.GetByIdAsync(branchId, cancellationToken);
        return branch is not null && branch.TenantId == currentTenant.TenantId;
    }

    private async Task<List<Service>> LoadServicesAsync(Guid branchId, IReadOnlyList<Guid>? serviceIds, CancellationToken cancellationToken)
    {
        var ids = (serviceIds ?? []).Distinct().ToList();
        var items = new List<Service>();

        foreach (var id in ids)
        {
            var service = await services.GetByIdAsync(id, cancellationToken);
            if (service is null) throw new NotFoundException("Service not found.");

            var serviceBranch = await branches.GetByIdAsync(service.BranchId, cancellationToken);
            if (serviceBranch is null || serviceBranch.TenantId != currentTenant.TenantId)
                throw new NotFoundException("Service not found.");

            if (service.BranchId != branchId)
                throw new ConflictException("Service does not belong to the professional's branch.");

            items.Add(service);
        }

        return items;
    }

    private static ProfessionalResponse Map(Professional professional)
    {
        return new ProfessionalResponse(
            professional.Id,
            professional.BranchId,
            professional.FullName,
            professional.IsActive,
            professional.Services.Select(x => x.Id).OrderBy(x => x).ToList());
    }
}
