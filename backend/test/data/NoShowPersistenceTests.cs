using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PeluAR.Application.Appointments;
using PeluAR.Data;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Data.Tests;

public sealed class NoShowPersistenceTests
{
    [Fact]
    public async Task MarkNoShowsAsync_PersistsNoShowStatus()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<PeluARDbContext>()
            .UseSqlite(connection)
            .UseSnakeCaseNamingConvention()
            .Options;
        await using var context = new PeluARDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var now = new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);
        var tenant = new Tenant("PeluAR");
        var branch = new Branch(tenant.Id, "Centro");
        var client = new Client(tenant.Id, "Juan", "12345678");
        var service = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var professional = new Professional(branch.Id, "Ana");
        var appointment = new Appointment(
            branch.Id, client.Id, service.Id, professional.Id,
            now.AddHours(-3), 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5);

        context.AddRange(tenant, branch, client, service, professional, appointment);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var serviceNoShow = new NoShowService(
            new EfRepository<Appointment>(context),
            new EfUnitOfWork(context),
            new FixedTimeProvider(now));

        var count = await serviceNoShow.MarkNoShowsAsync();
        context.ChangeTracker.Clear();
        var loaded = await context.Appointments.SingleAsync();

        Assert.Equal(1, count);
        Assert.Equal(AppointmentStatus.NoShow, loaded.Status);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }
}
