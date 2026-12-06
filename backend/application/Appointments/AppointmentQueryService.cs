using PeluAR.Application.Common;
using PeluAR.Domain;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Appointments;

public sealed class AppointmentQueryService(
    IRepository<Appointment> appointments,
    IRepository<Client> clients,
    IRepository<Service> services,
    IRepository<Professional> professionals,
    IRepository<Branch> branches,
    ICurrentTenant currentTenant) : IAppointmentQueryService
{
    public async Task<IReadOnlyList<AppointmentResponse>> ListAsync(AppointmentListQuery query, CancellationToken cancellationToken = default)
    {
        var branch = await branches.GetByIdAsync(query.BranchId, cancellationToken);
        if (branch is null || branch.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Branch not found.");

        AppointmentStatus? status = null;
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            if (!AppointmentMapper.TryParseApiStatus(query.Status, out var parsed))
                throw new DomainException("Status is invalid.");
            status = parsed;
        }

        var result = await appointments.ListAsync(
            x => x.BranchId == branch.Id
                && (query.ProfessionalId == null || x.ProfessionalId == query.ProfessionalId),
            cancellationToken);

        // shortcut: date/status filtering is in memory because SQLite cannot translate DateTimeOffset comparisons; move to provider-side filters when volume grows.
        var dayStart = SalonTime.ToUtc(query.Date, TimeOnly.MinValue);
        var dayEnd = SalonTime.ToUtc(query.Date.AddDays(1), TimeOnly.MinValue);
        var forDay = result
            .Where(x => x.StartAt >= dayStart && x.StartAt < dayEnd)
            .Where(x => status is null || x.Status == status)
            .OrderBy(x => x.StartAt)
            .ToList();

        return await MapManyAsync(forDay, cancellationToken);
    }

    public async Task<IReadOnlyList<AppointmentResponse>> ListByClientAsync(Guid clientId, CancellationToken cancellationToken = default)
    {
        var client = await clients.GetByIdAsync(clientId, cancellationToken);
        if (client is null || client.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Client not found.");

        var result = await appointments.ListAsync(x => x.ClientId == clientId, cancellationToken);
        return await MapManyAsync(result.OrderByDescending(x => x.StartAt).ToList(), cancellationToken);
    }

    public async Task<AppointmentResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var appointment = await appointments.GetByIdAsync(id, cancellationToken);
        if (appointment is null) throw new NotFoundException("Appointment not found.");

        var branch = await branches.GetByIdAsync(appointment.BranchId, cancellationToken);
        if (branch is null || branch.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Appointment not found.");

        var response = await MapManyAsync([appointment], cancellationToken);
        return response[0];
    }

    private async Task<IReadOnlyList<AppointmentResponse>> MapManyAsync(IReadOnlyList<Appointment> items, CancellationToken cancellationToken)
    {
        if (items.Count == 0) return [];

        var clientIds = items.Select(x => x.ClientId).Distinct().ToList();
        var serviceIds = items.Select(x => x.ServiceId).Distinct().ToList();
        var professionalIds = items.Select(x => x.ProfessionalId).Distinct().ToList();

        var clientMap = (await clients.ListAsync(x => clientIds.Contains(x.Id), cancellationToken)).ToDictionary(x => x.Id);
        var serviceMap = (await services.ListAsync(x => serviceIds.Contains(x.Id), cancellationToken)).ToDictionary(x => x.Id);
        var professionalMap = (await professionals.ListAsync(x => professionalIds.Contains(x.Id), cancellationToken)).ToDictionary(x => x.Id);

        var responses = new List<AppointmentResponse>(items.Count);
        foreach (var item in items)
        {
            if (!clientMap.TryGetValue(item.ClientId, out var client)
                || !serviceMap.TryGetValue(item.ServiceId, out var service)
                || !professionalMap.TryGetValue(item.ProfessionalId, out var professional))
                throw new NotFoundException("Appointment data is incomplete.");

            responses.Add(AppointmentMapper.Map(item, client, service, professional));
        }

        return responses;
    }
}
