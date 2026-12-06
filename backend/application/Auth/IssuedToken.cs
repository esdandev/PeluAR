namespace PeluAR.Application.Auth;

public sealed record IssuedToken(string Token, DateTimeOffset ExpiresAt);
