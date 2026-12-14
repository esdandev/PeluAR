namespace PeluAR.Application.Clients;

public sealed record ClientListQuery(string? Search, int Offset = 0, int Limit = 100);
