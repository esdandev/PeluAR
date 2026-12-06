using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PeluAR.Application.Notifications;
using PeluAR.Data;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Data.Tests;

public sealed class ReminderPersistenceTests
{
    [Fact]
    public async Task SendDueRemindersAsync_PersistsReminderTimestamp()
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
            now.AddHours(12), 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5);

        context.AddRange(tenant, branch, client, service, professional, appointment);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var reminders = new WhatsAppReminderService(
            new EfRepository<Appointment>(context),
            new EfRepository<Client>(context),
            new EfUnitOfWork(context),
            new FakeSender(),
            new WhatsAppOptions { Enabled = true },
            new FixedTimeProvider(now));

        var count = await reminders.SendDueRemindersAsync();
        context.ChangeTracker.Clear();
        var loaded = await context.Appointments.SingleAsync();

        Assert.Equal(1, count);
        Assert.NotNull(loaded.Reminder24hSentAt);
        Assert.Null(loaded.Reminder5hSentAt);
    }

    private sealed class FakeSender : IWhatsAppSender
    {
        public Task<bool> SendAsync(string phone, string message, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }
}
