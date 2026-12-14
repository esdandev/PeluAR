namespace PeluAR.Application.Availability;

public sealed record Holiday(DateOnly Date, string Name, string Type);
public interface IHolidayProvider
{
    Task<IReadOnlyList<Holiday>> GetAsync(int year, CancellationToken cancellationToken = default);
}
