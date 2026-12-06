namespace PeluAR.Application.TimeOffs;

public sealed record CreateTimeOffRequest(Guid BranchId, Guid? ProfessionalId, DateTimeOffset StartAt, DateTimeOffset EndAt, string? Reason);
