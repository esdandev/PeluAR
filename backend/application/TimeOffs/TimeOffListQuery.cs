namespace PeluAR.Application.TimeOffs;

public sealed record TimeOffListQuery(Guid? BranchId, Guid? ProfessionalId, DateTimeOffset? From, DateTimeOffset? To, int Offset = 0, int Limit = 100);
