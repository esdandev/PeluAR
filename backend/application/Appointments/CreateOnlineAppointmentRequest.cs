namespace PeluAR.Application.Appointments;

public sealed record CreateOnlineAppointmentRequest(
    Guid BranchId,
    Guid ServiceId,
    Guid ProfessionalId,
    DateTimeOffset StartAt,
    string ClientName,
    string ClientPhone);
