namespace PeluAR.Application.TimeOffs;

public sealed record TimeOffResponse(Guid Id, Guid BranchId, Guid? ProfessionalId, DateTimeOffset StartAt, DateTimeOffset EndAt, string? Reason);
