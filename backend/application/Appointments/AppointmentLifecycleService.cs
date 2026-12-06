using System.Data;
using PeluAR.Application.Availability;
using PeluAR.Application.Common;
using PeluAR.Domain;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Appointments;

public sealed class AppointmentLifecycleService(
    IRepository<Appointment> appointments,
    IRepository<Client> clients,
    IRepository<Service> services,
    IRepository<Professional> professionals,
    IRepository<Branch> branches,
    IUnitOfWork unitOfWork,
    IAvailabilityService availabilityService,
    ICurrentTenant currentTenant,
    TimeProvider timeProvider) : IAppointmentLifecycleService
{
    private static readonly TimeSpan ClientWindow = TimeSpan.FromHours(24);

    public async Task<AppointmentResponse> CancelByAdminAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var appointment = await GetAppointmentAsync(id, cancellationToken);
        await EnsureTenantAsync(appointment.BranchId, cancellationToken);
        return await CancelAsync(appointment, cancellationToken);
    }

    public async Task<AppointmentResponse> CancelByClientAsync(Guid id, ClientCancelAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        var appointment = await GetAppointmentAsync(id, cancellationToken);
        await EnsureClientPhoneAsync(appointment, request.Phone, cancellationToken);
        EnsureClientWindow(appointment);
        return await CancelAsync(appointment, cancellationToken);
    }

    public async Task<AppointmentResponse> MarkAttendedByAdminAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var appointment = await GetAppointmentAsync(id, cancellationToken);
        await EnsureTenantAsync(appointment.BranchId, cancellationToken);
        appointment.MarkAttended();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapAsync(appointment, cancellationToken);
    }

    public async Task<AppointmentResponse> RescheduleByAdminAsync(Guid id, AdminRescheduleAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        var appointment = await GetAppointmentAsync(id, cancellationToken);
        await EnsureTenantAsync(appointment.BranchId, cancellationToken);
        return await RescheduleAsync(appointment, request.StartAt, request.ProfessionalId, cancellationToken);
    }

    public async Task<AppointmentResponse> RescheduleByClientAsync(Guid id, ClientRescheduleAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        var appointment = await GetAppointmentAsync(id, cancellationToken);
        await EnsureClientPhoneAsync(appointment, request.Phone, cancellationToken);
        EnsureClientWindow(appointment);
        return await RescheduleAsync(appointment, request.StartAt, request.ProfessionalId, cancellationToken);
    }

    public async Task<AppointmentResponse> GetByClientAsync(Guid id, string phone, CancellationToken cancellationToken = default)
    {
        var appointment = await GetAppointmentAsync(id, cancellationToken);
        await EnsureClientPhoneAsync(appointment, phone, cancellationToken);
        return await MapAsync(appointment, cancellationToken);
    }

    public async Task<AvailabilityResponse> GetRescheduleAvailabilityAsync(Guid id, DateOnly date, Guid? professionalId = null, CancellationToken cancellationToken = default)
    {
        var appointment = await GetAppointmentAsync(id, cancellationToken);
        await EnsureTenantAsync(appointment.BranchId, cancellationToken);
        return await GetRescheduleAvailabilityCoreAsync(appointment, date, professionalId, cancellationToken);
    }

    public async Task<AvailabilityResponse> GetClientRescheduleAvailabilityAsync(Guid id, string phone, DateOnly date, Guid? professionalId = null, CancellationToken cancellationToken = default)
    {
        var appointment = await GetAppointmentAsync(id, cancellationToken);
        await EnsureClientPhoneAsync(appointment, phone, cancellationToken);
        return await GetRescheduleAvailabilityCoreAsync(appointment, date, professionalId, cancellationToken);
    }

    private async Task<AvailabilityResponse> GetRescheduleAvailabilityCoreAsync(Appointment appointment, DateOnly date, Guid? professionalId, CancellationToken cancellationToken)
    {
        if (date == default) throw new DomainException("Date is required.");
        var selectedProfessionalId = professionalId ?? appointment.ProfessionalId;

        var availability = await availabilityService.GetAsync(
            new AvailabilityQuery(appointment.BranchId, appointment.ServiceId, selectedProfessionalId, date),
            appointment.Id,
            appointment.DurationMinutes,
            appointment.BufferMinutes,
            cancellationToken);

        var clientAppointments = await appointments.ListAsync(
            x => x.ClientId == appointment.ClientId
                && x.Id != appointment.Id
                && x.Status != AppointmentStatus.Cancelled
                && x.Status != AppointmentStatus.NoShow,
            cancellationToken);

        var starts = availability.StartTimes
            .Where(start => !clientAppointments.Any(x => x.StartAt < start.AddMinutes(appointment.DurationMinutes) && start < x.EndAt))
            .ToList();

        return availability with { StartTimes = starts };
    }

    private async Task<AppointmentResponse> CancelAsync(Appointment appointment, CancellationToken cancellationToken)
    {
        appointment.Cancel();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapAsync(appointment, cancellationToken);
    }

    private async Task<AppointmentResponse> RescheduleAsync(Appointment appointment, DateTimeOffset startAt, Guid? newProfessionalId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var newStart = startAt.ToUniversalTime();
        var professionalId = newProfessionalId ?? appointment.ProfessionalId;

        if (newStart <= now) throw new ConflictException("The selected time is in the past.");
        if (newStart == appointment.StartAt && professionalId == appointment.ProfessionalId)
            throw new ConflictException("The appointment is already at that time.");

        var branch = await branches.GetByIdAsync(appointment.BranchId, cancellationToken)
            ?? throw new NotFoundException("Branch not found.");
        var service = await services.GetByIdAsync(appointment.ServiceId, cancellationToken);
        if (service is null || service.BranchId != branch.Id || !service.IsActive)
            throw new NotFoundException("Service not found.");

        var professional = await professionals.GetByIdWithIncludesAsync(professionalId, cancellationToken, x => x.Services);
        if (professional is null || professional.BranchId != branch.Id || !professional.IsActive)
            throw new NotFoundException("Professional not found.");
        if (professional.Services.All(x => x.Id != service.Id))
            throw new NotFoundException("Service is not enabled for the professional.");

        var localDate = SalonTime.ToLocalDate(newStart);
        var availability = await availabilityService.GetAsync(
            new AvailabilityQuery(branch.Id, service.Id, professionalId, localDate),
            appointment.Id,
            appointment.DurationMinutes,
            appointment.BufferMinutes,
            cancellationToken);
        if (!availability.StartTimes.Contains(newStart))
            throw new ConflictException("The selected time is not available.");

        await using var transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var endAt = newStart.AddMinutes(appointment.DurationMinutes);
        var blockingEnd = endAt.AddMinutes(appointment.BufferMinutes);
        var professionalAppointments = await appointments.ListAsync(
            x => x.ProfessionalId == professionalId
                && x.Id != appointment.Id
                && x.Status != AppointmentStatus.Cancelled
                && x.Status != AppointmentStatus.NoShow,
            cancellationToken);
        if (professionalAppointments.Any(x => x.StartAt < blockingEnd && newStart < x.EndAt.AddMinutes(x.BufferMinutes)))
            throw new ConflictException("The selected time is no longer available.");

        var clientAppointments = await appointments.ListAsync(
            x => x.ClientId == appointment.ClientId
                && x.Id != appointment.Id
                && x.Status != AppointmentStatus.Cancelled
                && x.Status != AppointmentStatus.NoShow,
            cancellationToken);
        if (clientAppointments.Any(x => x.StartAt < endAt && newStart < x.EndAt))
            throw new ConflictException("The client already has an appointment at that time.");

        appointment.Reschedule(newStart, professionalId, now);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await MapAsync(appointment, cancellationToken);
    }

    private async Task<Appointment> GetAppointmentAsync(Guid id, CancellationToken cancellationToken)
    {
        return await appointments.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Appointment not found.");
    }

    private async Task EnsureTenantAsync(Guid branchId, CancellationToken cancellationToken)
    {
        var branch = await branches.GetByIdAsync(branchId, cancellationToken);
        if (branch is null || branch.TenantId != currentTenant.TenantId)
            throw new NotFoundException("Appointment not found.");
    }

    private async Task EnsureClientPhoneAsync(Appointment appointment, string? phone, CancellationToken cancellationToken)
    {
        var client = await clients.GetByIdAsync(appointment.ClientId, cancellationToken)
            ?? throw new NotFoundException("Client not found.");

        string normalized;
        try
        {
            normalized = Client.NormalizePhone(phone ?? string.Empty);
        }
        catch (DomainException)
        {
            throw new UnauthorizedAccessException("Invalid client phone.");
        }

        if (client.Phone != normalized)
            throw new UnauthorizedAccessException("Invalid client phone.");
    }

    private void EnsureClientWindow(Appointment appointment)
    {
        if (appointment.StartAt - timeProvider.GetUtcNow() < ClientWindow)
            throw new ConflictException("The client window has passed.");
    }

    private async Task<AppointmentResponse> MapAsync(Appointment appointment, CancellationToken cancellationToken)
    {
        var client = await clients.GetByIdAsync(appointment.ClientId, cancellationToken)
            ?? throw new NotFoundException("Client not found.");
        var service = await services.GetByIdAsync(appointment.ServiceId, cancellationToken)
            ?? throw new NotFoundException("Service not found.");
        var professional = await professionals.GetByIdAsync(appointment.ProfessionalId, cancellationToken)
            ?? throw new NotFoundException("Professional not found.");

        return AppointmentMapper.Map(appointment, client, service, professional);
    }
}
