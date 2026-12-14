using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PeluAR.Application.Availability;

namespace PeluAR.Api.Tests.Infrastructure;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string TestEmail = "admin@peluar.test";
    public const string TestPassword = "Test123!";
    public const string TestJwtKey = "01234567890123456789012345678901-test-key";

    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"peluar-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={_dbPath};Default Timeout=1");
        builder.UseSetting("Jwt:Issuer", "PeluAR");
        builder.UseSetting("Jwt:Audience", "PeluAR.Dashboard");
        builder.UseSetting("Jwt:Key", TestJwtKey);
        builder.UseSetting("Jwt:ExpiryMinutes", "60");
        builder.UseSetting("Seed:TenantName", "PeluAR");
        builder.UseSetting("Seed:BranchName", "Casa Central");
        builder.UseSetting("Seed:AdminEmail", TestEmail);
        builder.UseSetting("Seed:AdminPassword", "");
        builder.UseSetting("WhatsApp:Enabled", "false");
        builder.ConfigureTestServices(services => { services.RemoveAll<IHolidayProvider>(); services.AddSingleton<IHolidayProvider, NoHolidays>(); });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && File.Exists(_dbPath))
        {
            try { File.Delete(_dbPath); } catch { }
        }
    }
}

internal sealed class NoHolidays : IHolidayProvider
{
    public Task<IReadOnlyList<Holiday>> GetAsync(int year, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Holiday>>([]);
}
