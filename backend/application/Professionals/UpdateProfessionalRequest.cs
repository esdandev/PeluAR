namespace PeluAR.Application.Professionals;

public sealed record UpdateProfessionalRequest(string FullName, bool IsActive, IReadOnlyList<Guid> ServiceIds);
