namespace PeluAR.Application.Availability;

public sealed record AvailabilityResponse(
    Guid BranchId,
    Guid ServiceId,
    Guid ProfessionalId,
    DateOnly Date,
    int DurationMinutes,
    int BufferMinutes,
    IReadOnlyList<DateTimeOffset> StartTimes);
