namespace PeluAR.Application.Appointments;

public sealed record AppointmentResponse(
    Guid Id,
    Guid BranchId,
    Guid ClientId,
    string ClientName,
    string ClientPhone,
    Guid ServiceId,
    string ServiceName,
    Guid ProfessionalId,
    string ProfessionalName,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    int DurationMinutes,
    int BufferMinutes,
    decimal Price,
    string Status);
