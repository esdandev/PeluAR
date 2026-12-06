namespace PeluAR.Application.Appointments;

public sealed record AdminRescheduleAppointmentRequest(DateTimeOffset StartAt, Guid? ProfessionalId);
