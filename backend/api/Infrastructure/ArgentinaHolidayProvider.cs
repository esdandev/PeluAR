using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using PeluAR.Application.Availability;

namespace PeluAR.Api.Infrastructure;

public sealed class ArgentinaHolidayProvider(HttpClient client, IMemoryCache cache) : IHolidayProvider
{
    public async Task<IReadOnlyList<Holiday>> GetAsync(int year, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"argentina-holidays:{year}";
        if (cache.TryGetValue<IReadOnlyList<Holiday>>(cacheKey, out var cached) && cached is not null) return cached;
        try
        {
            var items = await client.GetFromJsonAsync<HolidayItem[]>($"v1/feriados/{year}", cancellationToken);
            if (items is null || items.Length == 0 || items.Any(x => x is null || x.Date.Year != year || string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.Type)))
                throw new InvalidDataException("Holiday provider returned invalid or empty data.");
            IReadOnlyList<Holiday> result = items.Select(x => new Holiday(x.Date, x.Name!, x.Type!)).OrderBy(x => x.Date).ToArray();
            cache.Set(cacheKey, result, TimeSpan.FromHours(12));
            return result;
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or InvalidDataException || exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new HolidayProviderException(exception);
        }
    }

    private sealed record HolidayItem([property: JsonPropertyName("fecha")] DateOnly Date, [property: JsonPropertyName("nombre")] string? Name, [property: JsonPropertyName("tipo")] string? Type);
}
