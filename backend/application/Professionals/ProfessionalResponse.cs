namespace PeluAR.Application.Professionals;

public sealed record ProfessionalResponse(Guid Id, Guid BranchId, string FullName, bool IsActive, IReadOnlyList<Guid> ServiceIds);
