using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PeluAR.Application.Availability;
using PeluAR.Data;
using PeluAR.Domain.Entities;

namespace PeluAR.Data.Tests;

public sealed class AvailabilityPersistenceTests
{
    [Fact]
    public async Task GetAsync_UsesSchedulesFromEf()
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

        var availability = new AvailabilityService(
            new EfRepository<Branch>(context),
            new EfRepository<Service>(context),
            new EfRepository<Professional>(context),
            new EfRepository<Schedule>(context),
            new EfRepository<TimeOff>(context),
            new EfRepository<Appointment>(context),
            new FixedTimeProvider(new DateTimeOffset(2026, 12, 10, 0, 0, 0, TimeSpan.Zero)));

        var response = await availability.GetAsync(new AvailabilityQuery(branch.Id, service.Id, professional.Id, new DateOnly(2026, 12, 14)));

        Assert.Equal(10, response.StartTimes.Count);
        Assert.Equal(Utc(12, 0), response.StartTimes[0]);
        Assert.Equal(Utc(14, 15), response.StartTimes[^1]);
    }

    private static DateTimeOffset Utc(int hour, int minute)
    {
        return new DateTimeOffset(2026, 12, 14, hour, minute, 0, TimeSpan.Zero);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }
}
