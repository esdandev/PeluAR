using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Data.Tests;

public sealed class PeluARDbContextTests
{
    [Fact]
    public async Task PersistsAggregateGraphAndMaterializesFinalStatusAndHistory()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        await using var context = CreateContext(connection);
        await context.Database.EnsureCreatedAsync();

        var tenant = new Tenant("PeluAR");
        var branch = new Branch(tenant.Id, "Centro");
        var service = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var professional = new Professional(branch.Id, "Ana");
        professional.Services.Add(service);
        var backupProfessional = new Professional(branch.Id, "Beto");
        var client = new Client(tenant.Id, "Juan Perez", "+54 9 11 1234-5678");
        var appointment = new Appointment(branch.Id, client.Id, service.Id, professional.Id, new DateTimeOffset(2026, 12, 10, 13, 0, 0, TimeSpan.Zero), 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5);
        appointment.Reschedule(new DateTimeOffset(2026, 12, 11, 15, 0, 0, TimeSpan.Zero), backupProfessional.Id, new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.Zero));
        appointment.MarkAttended();

        context.AddRange(tenant, branch, service, professional, backupProfessional, client, appointment);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var loadedAppointment = await context.Appointments.Include(x => x.History).SingleAsync(x => x.Id == appointment.Id);
        var loadedProfessional = await context.Professionals.Include(x => x.Services).SingleAsync(x => x.Id == professional.Id);

        Assert.Equal(AppointmentStatus.Attended, loadedAppointment.Status);
        Assert.Equal(backupProfessional.Id, loadedAppointment.ProfessionalId);
        Assert.Equal(appointment.StartAt, loadedAppointment.StartAt);
        Assert.Equal(appointment.EndAt, loadedAppointment.EndAt);
        Assert.Equal(1500m, loadedAppointment.Price);
        Assert.Equal(5, loadedAppointment.BufferMinutes);
        var history = Assert.Single(loadedAppointment.History);
        Assert.Equal(professional.Id, history.PreviousProfessionalId);
        Assert.Contains(loadedProfessional.Services, x => x.Id == service.Id);
    }

    [Fact]
    public async Task RejectsDuplicatePhoneWithinTenant()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        await using var context = CreateContext(connection);
        await context.Database.EnsureCreatedAsync();

        var tenant = new Tenant("PeluAR");
        context.AddRange(tenant, new Client(tenant.Id, "Ana", "12345678"), new Client(tenant.Id, "Beto", "12345678"));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task RejectsDuplicateAdminEmailIgnoringCase()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        await using var context = CreateContext(connection);
        await context.Database.EnsureCreatedAsync();

        var tenant = new Tenant("PeluAR");
        context.AddRange(
            tenant,
            new AdminUser(tenant.Id, "admin@peluar.local", "hash-one"),
            new AdminUser(tenant.Id, "ADMIN@peluar.local", "hash-two"));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task PersistsAndReloadsAdminUser()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        await using var context = CreateContext(connection);
        await context.Database.EnsureCreatedAsync();

        var tenant = new Tenant("PeluAR");
        var admin = new AdminUser(tenant.Id, "Admin@PeluAR.Local", "hash");
        context.AddRange(tenant, admin);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var loaded = await context.AdminUsers.SingleAsync();

        Assert.Equal("admin@peluar.local", loaded.Email);
        Assert.Equal("hash", loaded.PasswordHash);
        Assert.True(loaded.IsActive);
    }

    [Fact]
    public async Task PersistsAndReloadsScheduleAndTimeOff()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        await using var context = CreateContext(connection);
        await context.Database.EnsureCreatedAsync();

        var tenant = new Tenant("PeluAR");
        var branch = new Branch(tenant.Id, "Centro");
        var schedule = new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0));
        var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.FromHours(-3));
        var timeOff = new TimeOff(branch.Id, null, start, start.AddHours(2), "Feriado");
        context.AddRange(tenant, branch, schedule, timeOff);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var loadedSchedule = await context.Schedules.SingleAsync();
        var loadedTimeOff = await context.TimeOffs.SingleAsync();

        Assert.Equal(DayOfWeek.Monday, loadedSchedule.DayOfWeek);
        Assert.Equal(new TimeOnly(9, 0), loadedSchedule.StartTime);
        Assert.Equal(new TimeOnly(18, 0), loadedSchedule.EndTime);
        Assert.Equal(start.ToUniversalTime(), loadedTimeOff.StartAt);
        Assert.Equal(TimeSpan.Zero, loadedTimeOff.StartAt.Offset);
        Assert.Equal("Feriado", loadedTimeOff.Reason);
    }

    private static PeluARDbContext CreateContext(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<PeluARDbContext>()
            .UseSqlite(connection)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new PeluARDbContext(options);
    }
}
