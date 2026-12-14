using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PeluAR.Application.Appointments;
using PeluAR.Application.Clients;
using PeluAR.Application.Common;
using PeluAR.Data;
using PeluAR.Domain.Entities;

namespace PeluAR.Data.Tests;

public sealed class ClientServicePersistenceTests
{
    [Fact]
    public async Task SearchAndUpdate_WorkAgainstEf()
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
        var juan = new Client(tenant.Id, "Juan Perez", "+54 9 11 1234-5678");
        var ana = new Client(tenant.Id, "Ana Gomez", "22222222");
        context.AddRange(tenant, juan, ana);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new ClientService(
            new EfRepository<Client>(context),
            new EfUnitOfWork(context),
            new EmptyAppointmentQueryService(),
            new FixedTenant(tenant.Id));

        var byName = await service.SearchAsync(new ClientListQuery("juan"));
        var byPhone = await service.SearchAsync(new ClientListQuery("1234"));

        Assert.Equal(juan.Id, Assert.Single(byName).Id);
        Assert.Equal(juan.Id, Assert.Single(byPhone).Id);
        var secondPage = await service.SearchAsync(new ClientListQuery(null, Offset: 1, Limit: 1));
        Assert.Equal(juan.Id, Assert.Single(secondPage).Id);

        var updated = await service.UpdateAsync(juan.Id, new UpdateClientRequest("Juan Gomez", "11112222", "  Vip  "));
        context.ChangeTracker.Clear();
        var loaded = await context.Clients.SingleAsync(x => x.Id == juan.Id);

        Assert.Equal("Juan Gomez", updated.FullName);
        Assert.Equal("Vip", updated.Notes);
        Assert.Equal("11112222", loaded.Phone);
        Assert.Equal("Vip", loaded.Notes);
    }

    private sealed class FixedTenant(Guid tenantId) : ICurrentTenant
    {
        public Guid TenantId { get; } = tenantId;
    }

    private sealed class EmptyAppointmentQueryService : IAppointmentQueryService
    {
        public Task<IReadOnlyList<AppointmentResponse>> ListAsync(AppointmentListQuery query, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<AppointmentResponse>>([]);
        }

        public Task<IReadOnlyList<AppointmentResponse>> ListByClientAsync(Guid clientId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<AppointmentResponse>>([]);
        }

        public Task<AppointmentSummaryResponse> GetSummaryAsync(Guid branchId, DateOnly date, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<AppointmentResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}
