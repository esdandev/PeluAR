namespace PeluAR.Application.Auth;

public sealed record LoginResponse(string Token, DateTimeOffset ExpiresAt, string Email, Guid TenantId);
