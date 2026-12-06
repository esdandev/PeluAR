using System.Data;
using PeluAR.Application.Availability;
using PeluAR.Application.Common;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Appointments;

public sealed class AppointmentBookingService(
    IRepository<Branch> branches,
    IRepository<Service> services,
    IRepository<Professional> professionals,
    IRepository<Client> clients,
    IRepository<Appointment> appointments,
    IUnitOfWork unitOfWork,
    IAvailabilityService availabilityService,
    ICurrentTenant currentTenant,
    TimeProvider timeProvider) : IAppointmentBookingService
{
    public async Task<AppointmentResponse> BookOnlineAsync(CreateOnlineAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        var startAt = request.StartAt.ToUniversalTime();
        var branch = await GetBranchAsync(request.BranchId, cancellationToken);
        var response = await BookCoreAsync(
            branch,
            request.ServiceId,
            request.ProfessionalId,
            startAt,
            null,
            request.ClientName,
            request.ClientPhone,
            cancellationToken);

        return response with { ClientName = request.ClientName.Trim(), ClientPhone = Client.NormalizePhone(request.ClientPhone) };
    }

    public async Task<AppointmentResponse> BookManualAsync(CreateManualAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        var branch = await GetBranchAsync(request.BranchId, cancellationToken);
        if (branch.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Branch not found.");

        return await BookCoreAsync(
            branch,
            request.ServiceId,
            request.ProfessionalId,
            request.StartAt.ToUniversalTime(),
            request.ClientId,
            request.ClientName,
            request.ClientPhone,
            cancellationToken);
    }

    private async Task<AppointmentResponse> BookCoreAsync(
        Branch branch,
        Guid serviceId,
        Guid professionalId,
        DateTimeOffset startAt,
        Guid? clientId,
        string? clientName,
        string? clientPhone,
        CancellationToken cancellationToken)
    {
        var service = await services.GetByIdAsync(serviceId, cancellationToken);
        if (service is null || service.BranchId != branch.Id || !service.IsActive)
            throw new NotFoundException("Service not found.");

        var professional = await professionals.GetByIdWithIncludesAsync(professionalId, cancellationToken, x => x.Services);
        if (professional is null || professional.BranchId != branch.Id || !professional.IsActive)
            throw new NotFoundException("Professional not found.");
        if (professional.Services.All(x => x.Id != service.Id))
            throw new NotFoundException("Service is not enabled for the professional.");

        if (startAt <= timeProvider.GetUtcNow())
            throw new ConflictException("The selected time is in the past.");

        var localDate = SalonTime.ToLocalDate(startAt);
        var availability = await availabilityService.GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, localDate), cancellationToken);
        if (!availability.StartTimes.Contains(startAt))
            throw new ConflictException("The selected time is not available.");

        await using var transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var endAt = startAt.AddMinutes(service.DurationMinutes);
        var blockingEnd = endAt.AddMinutes(service.BufferMinutes);
        var activeAppointments = await appointments.ListAsync(
            x => x.ProfessionalId == professional.Id
                && x.Status != AppointmentStatus.Cancelled
                && x.Status != AppointmentStatus.NoShow,
            cancellationToken);
        if (activeAppointments.Any(x => x.StartAt < blockingEnd && startAt < x.EndAt.AddMinutes(x.BufferMinutes)))
            throw new ConflictException("The selected time is no longer available.");

        var client = await ResolveClientAsync(branch, clientId, clientName, clientPhone, cancellationToken);

        var clientAppointments = await appointments.ListAsync(
            x => x.ClientId == client.Id
                && x.Status != AppointmentStatus.Cancelled
                && x.Status != AppointmentStatus.NoShow,
            cancellationToken);
        if (clientAppointments.Any(x => x.StartAt < endAt && startAt < x.EndAt))
            throw new ConflictException("The client already has an appointment at that time.");

        var appointment = new Appointment(
            branch.Id,
            client.Id,
            service.Id,
            professional.Id,
            startAt,
            service.DurationMinutes,
            service.Price,
            AppointmentStatus.Confirmed,
            service.BufferMinutes);

        await appointments.AddAsync(appointment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return AppointmentMapper.Map(appointment, client, service, professional);
    }

    private async Task<Client> ResolveClientAsync(Branch branch, Guid? clientId, string? clientName, string? clientPhone, CancellationToken cancellationToken)
    {
        if (clientId is not null)
        {
            var client = await clients.GetByIdAsync(clientId.Value, cancellationToken);
            if (client is null || client.TenantId != branch.TenantId)
                throw new NotFoundException("Client not found.");
            return client;
        }

        if (string.IsNullOrWhiteSpace(clientName) || string.IsNullOrWhiteSpace(clientPhone))
            throw new ConflictException("Client name and phone are required.");

        var normalizedPhone = Client.NormalizePhone(clientPhone);
        var matches = await clients.ListAsync(x => x.TenantId == branch.TenantId && x.Phone == normalizedPhone, cancellationToken);
        var existing = matches.SingleOrDefault();
        if (existing is not null) return existing;

        var created = new Client(branch.TenantId, clientName, normalizedPhone);
        await clients.AddAsync(created, cancellationToken);
        return created;
    }

    private async Task<Branch> GetBranchAsync(Guid id, CancellationToken cancellationToken)
    {
        return await branches.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Branch not found.");
    }
}
