using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PeluAR.Data;

public sealed class PeluARDbContextFactory : IDesignTimeDbContextFactory<PeluARDbContext>
{
    public PeluARDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("PELUAR_CONNECTION_STRING")
            ?? "Host=localhost;Database=peluar";

        var options = new DbContextOptionsBuilder<PeluARDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new PeluARDbContext(options);
    }
}
