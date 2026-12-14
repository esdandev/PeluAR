using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PeluAR.Api.Tests.Infrastructure;
using PeluAR.Application.Appointments;
using PeluAR.Application.Availability;
using PeluAR.Data;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Api.Tests;

public sealed class SqliteLifecycleIntegrationTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _fixture;

    public SqliteLifecycleIntegrationTests(ApiFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task PublicRescheduleAndCancel_PersistsHistoryAndReleasesSlot()
    {
        var initial = (await GetAvailabilityAsync()).StartTimes[0];
        var created = await BookAsync(initial, "40000001");
        var date = _fixture.Date.ToString("yyyy-MM-dd");
        var availabilityResponse = await _fixture.Client.GetAsync($"/api/bookings/{created.Id}/availability?phone=40000001&date={date}");
        availabilityResponse.EnsureSuccessStatusCode();
        var available = (await availabilityResponse.Content.ReadFromJsonAsync<AvailabilityResponse>())!;
        var next = available.StartTimes.Last();

        var response = await _fixture.Client.PostAsJsonAsync($"/api/bookings/{created.Id}/reschedule", new { phone = "40000001", startAt = next, professionalId = _fixture.ProfessionalId });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        var rescheduled = await response.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.Equal(next, rescheduled!.StartAt);

        using (var scope = _fixture.Factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();
            var persisted = await context.Set<Appointment>().Include(x => x.History).SingleAsync(x => x.Id == created.Id);
            Assert.Equal(next, persisted.StartAt);
            Assert.Single(persisted.History);
        }

        var cancellation = await _fixture.Client.PostAsJsonAsync($"/api/bookings/{created.Id}/cancel", new { phone = "40000001" });
        cancellation.EnsureSuccessStatusCode();
        var cancelled = await cancellation.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.Equal("cancelled", cancelled!.Status);
        Assert.Contains(next, (await GetAvailabilityAsync()).StartTimes);

        using var verifyScope = _fixture.Factory.Services.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<PeluARDbContext>();
        var saved = await verifyContext.Set<Appointment>().SingleAsync(x => x.Id == created.Id);
        Assert.Equal(AppointmentStatus.Cancelled, saved.Status);
    }

    [Fact]
    public async Task NoShowSweep_PersistsExpiredAppointment()
    {
        Guid appointmentId;
        using (var scope = _fixture.Factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();
            var branch = await context.Set<Branch>().SingleAsync(x => x.Id == _fixture.BranchId);
            var client = new Client(branch.TenantId, "Expired Client", "40000002");
            var appointment = new Appointment(_fixture.BranchId, client.Id, _fixture.ServiceId, _fixture.ProfessionalId, DateTimeOffset.UtcNow.AddHours(-3), 30, 1500m, AppointmentStatus.Confirmed);
            context.AddRange(client, appointment);
            await context.SaveChangesAsync();
            appointmentId = appointment.Id;
        }

        using (var scope = _fixture.Factory.Services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<INoShowService>();
            Assert.True(await service.MarkNoShowsAsync() >= 1);
        }

        using var verifyScope = _fixture.Factory.Services.CreateScope();
        var verifyContext = verifyScope.ServiceProvider.GetRequiredService<PeluARDbContext>();
        var persisted = await verifyContext.Set<Appointment>().SingleAsync(x => x.Id == appointmentId);
        Assert.Equal(AppointmentStatus.NoShow, persisted.Status);
    }

    [Fact]
    public async Task ConcurrentBookings_PersistOnlyOneAppointment()
    {
        var start = (await GetAvailabilityAsync()).StartTimes.Last();
        using var first = _fixture.Factory.CreateClient();
        using var second = _fixture.Factory.CreateClient();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<HttpResponseMessage> Book(HttpClient client, string phone)
        {
            await gate.Task;
            return await client.PostAsJsonAsync("/api/bookings", new { branchId = _fixture.BranchId, serviceId = _fixture.ServiceId, professionalId = _fixture.ProfessionalId, startAt = start, clientName = "Concurrent Client", clientPhone = phone });
        }

        var firstRequest = Task.Run(() => Book(first, "40000003"));
        var secondRequest = Task.Run(() => Book(second, "40000004"));
        gate.SetResult();
        var responses = await Task.WhenAll(firstRequest, secondRequest);
        Assert.Equal(new[] { HttpStatusCode.Created, HttpStatusCode.Conflict }, responses.Select(x => x.StatusCode).OrderBy(x => x).ToArray());

        using var scope = _fixture.Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();
        var appointments = await context.Set<Appointment>().Where(x => x.ProfessionalId == _fixture.ProfessionalId).ToListAsync();
        Assert.Single(appointments, x => x.StartAt == start && x.Status == AppointmentStatus.Confirmed);
    }

    [Fact]
    public async Task BookingWhileDatabaseIsWriteLocked_ReturnsConflict()
    {
        var start = (await GetAvailabilityAsync()).StartTimes[0];
        using var scope = _fixture.Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();
        await context.Database.OpenConnectionAsync();
        using var transaction = context.Database.GetDbConnection().BeginTransaction();

        var response = await _fixture.Client.PostAsJsonAsync("/api/bookings", new { branchId = _fixture.BranchId, serviceId = _fixture.ServiceId, professionalId = _fixture.ProfessionalId, startAt = start, clientName = "Locked Client", clientPhone = "40000005" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private async Task<AvailabilityResponse> GetAvailabilityAsync()
    {
        var date = _fixture.Date.ToString("yyyy-MM-dd");
        var response = await _fixture.Client.GetAsync($"/api/availability?branchId={_fixture.BranchId}&serviceId={_fixture.ServiceId}&professionalId={_fixture.ProfessionalId}&date={date}");
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AvailabilityResponse>())!;
    }

    private async Task<AppointmentResponse> BookAsync(DateTimeOffset start, string phone)
    {
        var response = await _fixture.Client.PostAsJsonAsync("/api/bookings", new { branchId = _fixture.BranchId, serviceId = _fixture.ServiceId, professionalId = _fixture.ProfessionalId, startAt = start, clientName = "Test Client", clientPhone = phone });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AppointmentResponse>())!;
    }
}
