using System.Net;
using Microsoft.Extensions.Caching.Memory;
using PeluAR.Api.Infrastructure;
using PeluAR.Application.Availability;

namespace PeluAR.Api.Tests;

public sealed class ArgentinaHolidayProviderTests
{
    [Fact]
    public async Task GetAsync_ValidData_IsCached()
    {
        var handler = new StubHandler("[{\"fecha\":\"2026-01-01\",\"nombre\":\"Año nuevo\",\"tipo\":\"inamovible\"}]");
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var client = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };
        var provider = new ArgentinaHolidayProvider(client, cache);
        var holidays = await provider.GetAsync(2026);
        await provider.GetAsync(2026);
        Assert.Equal(new DateOnly(2026, 1, 1), Assert.Single(holidays).Date);
        Assert.Equal(1, handler.Requests);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("not json")]
    [InlineData("[{\"fecha\":\"2027-01-01\",\"nombre\":\"X\",\"tipo\":\"inamovible\"}]")]
    public async Task GetAsync_InvalidData_FailsClosed(string json)
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var client = new HttpClient(new StubHandler(json)) { BaseAddress = new Uri("https://example.test/") };
        var provider = new ArgentinaHolidayProvider(client, cache);
        await Assert.ThrowsAsync<HolidayProviderException>(() => provider.GetAsync(2026));
    }

    private sealed class StubHandler(string json) : HttpMessageHandler
    {
        public int Requests { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json") });
        }
    }
}
