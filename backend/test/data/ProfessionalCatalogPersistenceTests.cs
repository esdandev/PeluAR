using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PeluAR.Application.Common;
using PeluAR.Application.Professionals;
using PeluAR.Data;
using PeluAR.Domain.Entities;

namespace PeluAR.Data.Tests;

public sealed class ProfessionalCatalogPersistenceTests
{
    [Fact]
    public async Task CreateAndUpdateWithExistingServices_DoesNotDuplicateOrConflict()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<PeluARDbContext>()
            .UseSqlite(connection)
            .UseSnakeCaseNamingConvention()
            .Options;
        await using var context = new PeluARDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var tenant = new Tenant("PeluAR");
        var branch = new Branch(tenant.Id, "Centro");
        var service = new Service(branch.Id, "Corte", 30, 5, 1500m);
        context.AddRange(tenant, branch, service);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var serviceCatalog = new ProfessionalCatalogService(
            new EfRepository<Professional>(context),
            new EfRepository<Branch>(context),
            new EfRepository<Service>(context),
            new EfUnitOfWork(context),
            new FixedTenant(tenant.Id));

        var created = await serviceCatalog.CreateAsync(new CreateProfessionalRequest(branch.Id, "Ana", [service.Id]));
        context.ChangeTracker.Clear();

        var update = await serviceCatalog.UpdateAsync(created.Id, new UpdateProfessionalRequest("  Ana Perez  ", false, [service.Id]));
        context.ChangeTracker.Clear();

        var loaded = await context.Professionals.Include(x => x.Services).SingleAsync();
        Assert.Equal("Ana Perez", update.FullName);
        Assert.False(update.IsActive);
        Assert.Equal(1, await context.Professionals.CountAsync());
        Assert.Equal(1, await context.Services.CountAsync());
        Assert.Equal(service.Id, Assert.Single(loaded.Services).Id);
    }

    private sealed class FixedTenant(Guid tenantId) : ICurrentTenant
    {
        public Guid TenantId { get; } = tenantId;
    }
}
