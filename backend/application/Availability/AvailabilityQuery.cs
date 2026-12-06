namespace PeluAR.Application.Availability;

public sealed record AvailabilityQuery(Guid BranchId, Guid ServiceId, Guid ProfessionalId, DateOnly Date);
