namespace PeluAR.Application.Services;

public sealed record CreateServiceRequest(Guid BranchId, string Name, int DurationMinutes, int BufferMinutes, decimal Price);
