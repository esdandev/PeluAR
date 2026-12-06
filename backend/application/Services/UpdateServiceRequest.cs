namespace PeluAR.Application.Services;

public sealed record UpdateServiceRequest(string Name, int DurationMinutes, int BufferMinutes, decimal Price, bool IsActive);
