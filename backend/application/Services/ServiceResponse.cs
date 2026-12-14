namespace PeluAR.Application.Services;

public sealed record ServiceResponse(Guid Id, Guid BranchId, string Name, int DurationMinutes, int BufferMinutes, decimal Price, bool IsActive, string? PhotoUrl = null);
