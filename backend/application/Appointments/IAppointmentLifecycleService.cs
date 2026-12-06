using PeluAR.Application.Availability;

namespace PeluAR.Application.Appointments;

public interface IAppointmentLifecycleService
{
    Task<AppointmentResponse> CancelByAdminAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AppointmentResponse> CancelByClientAsync(Guid id, ClientCancelAppointmentRequest request, CancellationToken cancellationToken = default);
    Task<AppointmentResponse> MarkAttendedByAdminAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AppointmentResponse> RescheduleByAdminAsync(Guid id, AdminRescheduleAppointmentRequest request, CancellationToken cancellationToken = default);
    Task<AppointmentResponse> RescheduleByClientAsync(Guid id, ClientRescheduleAppointmentRequest request, CancellationToken cancellationToken = default);
    Task<AvailabilityResponse> GetRescheduleAvailabilityAsync(Guid id, DateOnly date, Guid? professionalId = null, CancellationToken cancellationToken = default);
    Task<AppointmentResponse> GetByClientAsync(Guid id, string phone, CancellationToken cancellationToken = default);
    Task<AvailabilityResponse> GetClientRescheduleAvailabilityAsync(Guid id, string phone, DateOnly date, Guid? professionalId = null, CancellationToken cancellationToken = default);
}
