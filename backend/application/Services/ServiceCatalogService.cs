using PeluAR.Application.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Services;

public sealed class ServiceCatalogService(IRepository<Service> services, IRepository<Branch> branches, IUnitOfWork unitOfWork, ICurrentTenant currentTenant) : IServiceCatalogService
{
    public async Task<IReadOnlyList<ServiceResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var branchIds = (await branches.ListAsync(x => x.TenantId == currentTenant.TenantId, cancellationToken))
            .Select(x => x.Id)
            .ToList();
        if (branchIds.Count == 0) return [];

        var result = await services.ListAsync(x => branchIds.Contains(x.BranchId), cancellationToken);
        return result.OrderBy(x => x.Name).Select(Map).ToList();
    }

    public async Task<ServiceResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Map(await GetOwnedServiceAsync(id, cancellationToken));
    }

    public async Task<ServiceResponse> CreateAsync(CreateServiceRequest request, CancellationToken cancellationToken = default)
    {
        var branch = await branches.GetByIdAsync(request.BranchId, cancellationToken);
        if (branch is null || branch.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Branch not found.");

        var service = new Service(branch.Id, request.Name, request.DurationMinutes, request.BufferMinutes, request.Price);
        await services.AddAsync(service, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(service);
    }

    public async Task<ServiceResponse> UpdateAsync(Guid id, UpdateServiceRequest request, CancellationToken cancellationToken = default)
    {
        var service = await GetOwnedServiceAsync(id, cancellationToken);
        service.UpdateDetails(request.Name, request.DurationMinutes, request.BufferMinutes, request.Price, request.IsActive);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(service);
    }

    public async Task<ServiceResponse> UpdatePhotoAsync(Guid id, string? photoUrl, CancellationToken cancellationToken = default)
    {
        var service = await GetOwnedServiceAsync(id, cancellationToken);
        service.SetPhotoUrl(photoUrl);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(service);
    }

    private async Task<Service> GetOwnedServiceAsync(Guid id, CancellationToken cancellationToken)
    {
        var service = await services.GetByIdAsync(id, cancellationToken);
        if (service is null) throw new NotFoundException("Service not found.");

        var branch = await branches.GetByIdAsync(service.BranchId, cancellationToken);
        if (branch is null || branch.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Service not found.");

        return service;
    }

    private static ServiceResponse Map(Service service)
    {
        return new ServiceResponse(service.Id, service.BranchId, service.Name, service.DurationMinutes, service.BufferMinutes, service.Price, service.IsActive, service.PhotoUrl);
    }
}
