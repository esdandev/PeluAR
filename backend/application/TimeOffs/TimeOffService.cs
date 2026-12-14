using PeluAR.Application.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.TimeOffs;

public sealed class TimeOffService(IRepository<TimeOff> timeOffs, IRepository<Branch> branches, IRepository<Professional> professionals, IUnitOfWork unitOfWork, ICurrentTenant currentTenant) : ITimeOffService
{
    public async Task<IReadOnlyList<TimeOffResponse>> ListAsync(Guid? branchId, Guid? professionalId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken cancellationToken = default)
    {
        var branchIds = await GetTenantBranchIdsAsync(cancellationToken);
        if (branchIds.Count == 0) return [];

        var fromUtc = from?.ToUniversalTime();
        var toUtc = to?.ToUniversalTime();
        var result = await timeOffs.ListAsync(
            x => branchIds.Contains(x.BranchId)
                && (branchId == null || x.BranchId == branchId)
                && (professionalId == null || x.ProfessionalId == professionalId),
            cancellationToken);

        // SQLite cannot translate DateTimeOffset comparisons.
        return result.Where(x => (fromUtc == null || x.EndAt > fromUtc) && (toUtc == null || x.StartAt < toUtc))
            .OrderBy(x => x.StartAt).Select(Map).ToList();
    }

    public async Task<TimeOffResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Map(await GetOwnedTimeOffAsync(id, cancellationToken));
    }

    public async Task<TimeOffResponse> CreateAsync(CreateTimeOffRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureBranchOwnedAsync(request.BranchId, cancellationToken);
        await EnsureProfessionalBelongsToBranchAsync(request.ProfessionalId, request.BranchId, cancellationToken);

        var existing = await timeOffs.ListAsync(
            x => x.BranchId == request.BranchId && x.ProfessionalId == request.ProfessionalId,
            cancellationToken);
        if (existing.Any(x => x.StartAt < request.EndAt && request.StartAt < x.EndAt))
            throw new ConflictException("Time off overlaps an existing time off.");

        var timeOff = new TimeOff(request.BranchId, request.ProfessionalId, request.StartAt, request.EndAt, request.Reason);
        await timeOffs.AddAsync(timeOff, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(timeOff);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var timeOff = await GetOwnedTimeOffAsync(id, cancellationToken);
        timeOffs.Remove(timeOff);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<TimeOff> GetOwnedTimeOffAsync(Guid id, CancellationToken cancellationToken)
    {
        var timeOff = await timeOffs.GetByIdAsync(id, cancellationToken);
        if (timeOff is null || !await IsTenantBranchAsync(timeOff.BranchId, cancellationToken))
            throw new NotFoundException("Time off not found.");

        return timeOff;
    }

    private async Task<List<Guid>> GetTenantBranchIdsAsync(CancellationToken cancellationToken)
    {
        var result = await branches.ListAsync(x => x.TenantId == currentTenant.TenantId, cancellationToken);
        return result.Select(x => x.Id).ToList();
    }

    private async Task EnsureBranchOwnedAsync(Guid branchId, CancellationToken cancellationToken)
    {
        if (!await IsTenantBranchAsync(branchId, cancellationToken))
            throw new NotFoundException("Branch not found.");
    }

    private async Task<bool> IsTenantBranchAsync(Guid branchId, CancellationToken cancellationToken)
    {
        var branch = await branches.GetByIdAsync(branchId, cancellationToken);
        return branch is not null && branch.TenantId == currentTenant.TenantId;
    }

    private async Task EnsureProfessionalBelongsToBranchAsync(Guid? professionalId, Guid branchId, CancellationToken cancellationToken)
    {
        if (professionalId is null) return;

        var professional = await professionals.GetByIdAsync(professionalId.Value, cancellationToken);
        if (professional is null || professional.BranchId != branchId)
            throw new NotFoundException("Professional not found.");
    }

    private static TimeOffResponse Map(TimeOff timeOff)
    {
        return new TimeOffResponse(timeOff.Id, timeOff.BranchId, timeOff.ProfessionalId, timeOff.StartAt, timeOff.EndAt, timeOff.Reason);
    }
}
