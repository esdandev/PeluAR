using PeluAR.Application.Availability;

namespace PeluAR.Data.Tests;

internal sealed class NoHolidays : IHolidayProvider
{
    public Task<IReadOnlyList<Holiday>> GetAsync(int year, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Holiday>>([]);
}
