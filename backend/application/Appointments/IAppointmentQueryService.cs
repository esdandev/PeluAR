namespace PeluAR.Application.Appointments;

public interface IAppointmentQueryService
{
    Task<IReadOnlyList<AppointmentResponse>> ListAsync(AppointmentListQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentResponse>> ListByClientAsync(Guid clientId, CancellationToken cancellationToken = default);
    Task<AppointmentResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AppointmentSummaryResponse> GetSummaryAsync(Guid branchId, DateOnly date, CancellationToken cancellationToken = default);
}
