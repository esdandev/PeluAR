using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PeluAR.Data;

namespace PeluAR.Api.Tests.Infrastructure;

public sealed class ProductionConfigurationTests
{
    [Fact]
    public async Task HealthEndpointsRespondWithoutAuthentication()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/ready")).StatusCode);
    }

    [Fact]
    public async Task ReadinessFailsWhenSchemaIsMissing()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();
        await context.Database.ExecuteSqlRawAsync("DROP TABLE admin_users");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/health/ready")).StatusCode);
    }

    [Fact]
    public void ForwardedHeadersTrustOnlyConfiguredProxy()
    {
        using var factory = new ApiFactory();
        using var configured = factory.WithWebHostBuilder(builder => builder.UseSetting("ReverseProxy:KnownProxies:0", "192.0.2.10"));
        using var client = configured.CreateClient();
        var options = configured.Services.GetRequiredService<IOptions<ForwardedHeadersOptions>>().Value;

        Assert.Equal(ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto, options.ForwardedHeaders);
        Assert.Equal(1, options.ForwardLimit);
        Assert.Equal([IPAddress.Parse("192.0.2.10")], options.KnownProxies);
        Assert.Empty(options.KnownIPNetworks);
    }

    [Theory]
    [InlineData("192.0.2.10", HttpStatusCode.BadRequest)]
    [InlineData("192.0.2.11", HttpStatusCode.TooManyRequests)]
    public async Task LoginRateLimitUsesForwardedIpOnlyFromTrustedProxy(string remoteIp, HttpStatusCode expected)
    {
        using var factory = new ApiFactory();
        using var configured = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ReverseProxy:KnownProxies:0", "192.0.2.10");
            builder.ConfigureServices(services => services.AddSingleton<IStartupFilter>(new RemoteIpStartupFilter(IPAddress.Parse(remoteIp))));
        });
        using var client = configured.CreateClient();
        HttpResponseMessage? response = null;
        for (var i = 1; i <= 6; i++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login") { Content = JsonContent.Create(new { email = "", password = "" }) };
            request.Headers.Add("X-Forwarded-For", $"198.51.100.{i}");
            response?.Dispose();
            response = await client.SendAsync(request);
        }

        using (response)
            Assert.Equal(expected, response!.StatusCode);
    }

    private sealed class RemoteIpStartupFilter(IPAddress address) : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use(async (context, nextMiddleware) =>
            {
                context.Connection.RemoteIpAddress = address;
                await nextMiddleware();
            });
            next(app);
        };
    }
}
