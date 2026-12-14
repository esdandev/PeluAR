using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PeluAR.Application.Appointments;
using PeluAR.Application.Availability;
using PeluAR.Application.Common;
using PeluAR.Data;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Data.Tests;

public sealed class BookingPersistenceTests
{
    [Fact]
    public async Task BookOnlineAsync_PersistsConfirmedAppointmentAndClient()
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
        var professional = new Professional(branch.Id, "Ana");
        professional.SetServices([service]);
        var schedules = new[]
        {
            new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0)),
            new Schedule(branch.Id, professional.Id, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0))
        };
        context.AddRange(tenant, branch, service, professional);
        context.AddRange(schedules);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var timeProvider = new FixedTimeProvider(new DateTimeOffset(2026, 12, 10, 0, 0, 0, TimeSpan.Zero));
        var availability = new AvailabilityService(
            new EfRepository<Branch>(context),
            new EfRepository<Service>(context),
            new EfRepository<Professional>(context),
            new EfRepository<Schedule>(context),
            new EfRepository<TimeOff>(context),
            new EfRepository<Appointment>(context),
            timeProvider, new NoHolidays());
        var booking = new AppointmentBookingService(
            new EfRepository<Branch>(context),
            new EfRepository<Service>(context),
            new EfRepository<Professional>(context),
            new EfRepository<Client>(context),
            new EfRepository<Appointment>(context),
            new EfUnitOfWork(context),
            availability,
            new FixedTenant(tenant.Id),
            timeProvider);

        var start = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
        var response = await booking.BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, start, "Juan Perez", "+54 9 11 1234-5678"));

        context.ChangeTracker.Clear();
        var loadedAppointment = await context.Appointments.SingleAsync();
        var loadedClient = await context.Clients.SingleAsync();

        Assert.Equal("confirmed", response.Status);
        Assert.Equal(AppointmentStatus.Confirmed, loadedAppointment.Status);
        Assert.Equal(30, loadedAppointment.DurationMinutes);
        Assert.Equal(5, loadedAppointment.BufferMinutes);
        Assert.Equal(1500m, loadedAppointment.Price);
        Assert.Equal("5491112345678", loadedClient.Phone);
        Assert.Equal(1, await context.Appointments.CountAsync());
        Assert.Equal(1, await context.Clients.CountAsync());

        await Assert.ThrowsAsync<ConflictException>(() =>
            booking.BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, start, "Otro", "87654321")));
    }

    [Fact]
    public async Task UniqueActiveAppointmentIndex_RejectsDuplicateAndAllowsCancelled()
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
        var professional = new Professional(branch.Id, "Ana");
        var clientA = new Client(tenant.Id, "Ana", "11111111");
        var clientB = new Client(tenant.Id, "Beto", "22222222");
        var start = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
        var confirmed = new Appointment(branch.Id, clientA.Id, service.Id, professional.Id, start, 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5);
        context.AddRange(tenant, branch, service, professional, clientA, clientB, confirmed);
        await context.SaveChangesAsync();

        var duplicate = new Appointment(branch.Id, clientB.Id, service.Id, professional.Id, start, 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5);
        context.Add(duplicate);
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        context.Entry(duplicate).State = EntityState.Detached;

        var cancelled = new Appointment(branch.Id, clientB.Id, service.Id, professional.Id, start, 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5);
        cancelled.Cancel();
        context.Add(cancelled);
        await context.SaveChangesAsync();

        Assert.Equal(2, await context.Appointments.CountAsync());
    }

    [Fact]
    public async Task RescheduleByAdminAsync_PersistsHistory()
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
        var professional = new Professional(branch.Id, "Ana");
        professional.SetServices([service]);
        var client = new Client(tenant.Id, "Juan Perez", "12345678");
        var start = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
        var newStart = new DateTimeOffset(2026, 12, 14, 13, 0, 0, TimeSpan.Zero);
        var appointment = new Appointment(branch.Id, client.Id, service.Id, professional.Id, start, 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5);
        var schedules = new[]
        {
            new Schedule(branch.Id, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0)),
            new Schedule(branch.Id, professional.Id, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0))
        };
        context.AddRange(tenant, branch, service, professional, client, appointment);
        context.AddRange(schedules);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var timeProvider = new FixedTimeProvider(new DateTimeOffset(2026, 12, 10, 0, 0, 0, TimeSpan.Zero));
        var availability = new AvailabilityService(
            new EfRepository<Branch>(context),
            new EfRepository<Service>(context),
            new EfRepository<Professional>(context),
            new EfRepository<Schedule>(context),
            new EfRepository<TimeOff>(context),
            new EfRepository<Appointment>(context),
            timeProvider, new NoHolidays());
        var lifecycle = new AppointmentLifecycleService(
            new EfRepository<Appointment>(context),
            new EfRepository<Client>(context),
            new EfRepository<Service>(context),
            new EfRepository<Professional>(context),
            new EfRepository<Branch>(context),
            new EfUnitOfWork(context),
            availability,
            new FixedTenant(tenant.Id),
            timeProvider);

        var response = await lifecycle.RescheduleByAdminAsync(appointment.Id, new AdminRescheduleAppointmentRequest(newStart, null));

        context.ChangeTracker.Clear();
        var loaded = await context.Appointments.Include(x => x.History).SingleAsync();
        var history = Assert.Single(loaded.History);

        Assert.Equal("confirmed", response.Status);
        Assert.Equal(newStart, loaded.StartAt);
        Assert.Equal(start, history.PreviousStartAt);
        Assert.Equal(start.AddMinutes(30), history.PreviousEndAt);
        Assert.Equal(professional.Id, history.PreviousProfessionalId);
        Assert.Equal(1, await context.AppointmentHistories.CountAsync());
    }

    private sealed class FixedTenant(Guid tenantId) : ICurrentTenant
    {
        public Guid TenantId { get; } = tenantId;
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }
}
