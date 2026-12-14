using PeluAR.Application.Appointments;
using PeluAR.Application.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Clients;

public sealed class ClientService(IRepository<Client> clients, IUnitOfWork unitOfWork, IAppointmentQueryService appointmentQuery, ICurrentTenant currentTenant) : IClientService
{
    public async Task<IReadOnlyList<ClientSummary>> SearchAsync(ClientListQuery query, CancellationToken cancellationToken = default)
    {
        var term = query.Search?.Trim();
        IReadOnlyList<Client> result;

        if (string.IsNullOrEmpty(term))
        {
            result = await clients.ListPageAsync(x => x.TenantId == currentTenant.TenantId, x => x.FullName, x => x.Id, query.Offset, query.Limit, cancellationToken);
        }
        else
        {
            var digits = new string(term.Where(char.IsDigit).ToArray());
            var nameTerm = term.ToLowerInvariant();
            result = digits.Length > 0
                ? await clients.ListPageAsync(
                    x => x.TenantId == currentTenant.TenantId
                        && (x.FullName.ToLower().Contains(nameTerm) || x.Phone.Contains(digits)),
                    x => x.FullName, x => x.Id, query.Offset, query.Limit, cancellationToken)
                : await clients.ListPageAsync(
                    x => x.TenantId == currentTenant.TenantId && x.FullName.ToLower().Contains(nameTerm),
                    x => x.FullName, x => x.Id, query.Offset, query.Limit, cancellationToken);
        }

        return result
            .Select(x => new ClientSummary(x.Id, x.FullName, x.Phone))
            .ToList();
    }

    public async Task<ClientDetailResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var client = await GetOwnedClientAsync(id, cancellationToken);
        var history = await appointmentQuery.ListByClientAsync(id, cancellationToken);
        return new ClientDetailResponse(client.Id, client.FullName, client.Phone, client.Notes, history);
    }

    public async Task<ClientDetailResponse> UpdateAsync(Guid id, UpdateClientRequest request, CancellationToken cancellationToken = default)
    {
        var client = await GetOwnedClientAsync(id, cancellationToken);
        var normalizedPhone = Client.NormalizePhone(request.Phone);
        var duplicates = await clients.ListAsync(
            x => x.TenantId == currentTenant.TenantId && x.Phone == normalizedPhone && x.Id != id,
            cancellationToken);
        if (duplicates.Count > 0) throw new ConflictException("Phone already exists.");

        client.UpdateDetails(request.FullName, normalizedPhone, request.Notes);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var history = await appointmentQuery.ListByClientAsync(id, cancellationToken);
        return new ClientDetailResponse(client.Id, client.FullName, client.Phone, client.Notes, history);
    }

    private async Task<Client> GetOwnedClientAsync(Guid id, CancellationToken cancellationToken)
    {
        var client = await clients.GetByIdAsync(id, cancellationToken);
        if (client is null || client.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Client not found.");
        return client;
    }
}
