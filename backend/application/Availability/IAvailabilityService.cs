namespace PeluAR.Application.Availability;

public interface IAvailabilityService
{
    Task<AvailabilityResponse> GetAsync(AvailabilityQuery query, CancellationToken cancellationToken = default);
    Task<AvailabilityResponse> GetAsync(AvailabilityQuery query, Guid? excludeAppointmentId, int? durationMinutes, int? bufferMinutes, CancellationToken cancellationToken = default);
}
