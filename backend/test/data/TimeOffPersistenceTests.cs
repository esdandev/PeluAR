using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PeluAR.Application.Common;
using PeluAR.Application.TimeOffs;
using PeluAR.Data;
using PeluAR.Domain.Entities;

namespace PeluAR.Data.Tests;

public sealed class TimeOffPersistenceTests
{
    [Fact]
    public async Task ListAsync_FiltersDateRangeAndTenantAgainstSqlite()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<PeluARDbContext>().UseSqlite(connection).UseSnakeCaseNamingConvention().Options;
        await using var context = new PeluARDbContext(options);
        await context.Database.EnsureCreatedAsync();
        var tenant = new Tenant("PeluAR");
        var foreignTenant = new Tenant("Otra");
        var branch = new Branch(tenant.Id, "Centro");
        var foreignBranch = new Branch(foreignTenant.Id, "Otra");
        var start = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
        var included = new TimeOff(branch.Id, null, start, start.AddHours(2), "Incluido");
        context.AddRange(tenant, foreignTenant, branch, foreignBranch, included,
            new TimeOff(branch.Id, null, start.AddHours(-2), start, "Antes"),
            new TimeOff(branch.Id, null, start.AddHours(2), start.AddHours(3), "Después"),
            new TimeOff(foreignBranch.Id, null, start, start.AddHours(1), "Ajeno"));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new TimeOffService(new EfRepository<TimeOff>(context), new EfRepository<Branch>(context),
            new EfRepository<Professional>(context), new EfUnitOfWork(context), new FixedTenant(tenant.Id));

        var result = await service.ListAsync(new TimeOffListQuery(branch.Id, null, start, start.AddHours(2)));

        Assert.Equal(included.Id, Assert.Single(result).Id);
    }

    private sealed class FixedTenant(Guid tenantId) : ICurrentTenant
    {
        public Guid TenantId { get; } = tenantId;
    }
}
