namespace PeluAR.Application.Professionals;

public sealed record CreateProfessionalRequest(Guid BranchId, string FullName, IReadOnlyList<Guid> ServiceIds);
