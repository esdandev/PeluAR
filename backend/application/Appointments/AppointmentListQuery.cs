namespace PeluAR.Application.Appointments;

public sealed record AppointmentListQuery(Guid BranchId, DateOnly Date, Guid? ProfessionalId, string? Status, int Offset = 0, int Limit = 100);
