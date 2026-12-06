namespace PeluAR.Application.Appointments;

public sealed record AppointmentListQuery(Guid BranchId, DateOnly Date, Guid? ProfessionalId, string? Status);
