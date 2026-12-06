namespace PeluAR.Application.Appointments;

public sealed record ClientRescheduleAppointmentRequest(string Phone, DateTimeOffset StartAt, Guid? ProfessionalId);
