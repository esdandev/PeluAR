namespace PeluAR.Application.Appointments;

public sealed record CreateManualAppointmentRequest(
    Guid BranchId,
    Guid ServiceId,
    Guid ProfessionalId,
    DateTimeOffset StartAt,
    Guid? ClientId,
    string? ClientName,
    string? ClientPhone);
