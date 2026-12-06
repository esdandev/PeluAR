namespace PeluAR.Application.Appointments;

public interface IAppointmentBookingService
{
    Task<AppointmentResponse> BookOnlineAsync(CreateOnlineAppointmentRequest request, CancellationToken cancellationToken = default);
    Task<AppointmentResponse> BookManualAsync(CreateManualAppointmentRequest request, CancellationToken cancellationToken = default);
}
