using System.Net;
using System.Net.Http.Json;
using PeluAR.Api.Tests.Infrastructure;
using PeluAR.Application.Appointments;
using PeluAR.Application.Availability;
using PeluAR.Application.PublicCatalog;

namespace PeluAR.Api.Tests;

public sealed class ApiIntegrationTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _fixture;

    public ApiIntegrationTests(ApiFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void Login_WithSeededAdmin_ReturnsToken()
    {
        Assert.False(string.IsNullOrWhiteSpace(_fixture.Token));
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_Returns401ProblemDetails()
    {
        using var client = _fixture.Factory.CreateClient();
        var date = _fixture.Date.ToString("yyyy-MM-dd");

        var response = await client.GetAsync($"/api/appointments?branchId={_fixture.BranchId}&date={date}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task PublicCatalog_IsAnonymousAndReturnsSalonCatalog()
    {
        using var client = _fixture.Factory.CreateClient();

        var response = await client.GetAsync("/api/public/catalog");

        response.EnsureSuccessStatusCode();
        var catalog = await response.Content.ReadFromJsonAsync<PublicCatalogResponse>();
        Assert.NotNull(catalog);
        Assert.Contains(catalog.Branches, x => x.Id == _fixture.BranchId);
        Assert.Contains(catalog.Services, x => x.Id == _fixture.ServiceId);
        Assert.Contains(catalog.Professionals, x => x.Id == _fixture.ProfessionalId);
        Assert.DoesNotContain(catalog.Branches, x => x.Id == _fixture.ForeignBranchId);
    }

    [Fact]
    public async Task BookingFlow_CreatesAppointmentAndMarksAttended()
    {
        var date = _fixture.Date.ToString("yyyy-MM-dd");
        var availabilityResponse = await _fixture.Client.GetAsync(
            $"/api/availability?branchId={_fixture.BranchId}&serviceId={_fixture.ServiceId}&professionalId={_fixture.ProfessionalId}&date={date}");
        availabilityResponse.EnsureSuccessStatusCode();
        var availability = await availabilityResponse.Content.ReadFromJsonAsync<AvailabilityResponse>();
        Assert.NotNull(availability);
        Assert.NotEmpty(availability.StartTimes);

        var start = availability.StartTimes[0];
        var bookingResponse = await _fixture.Client.PostAsJsonAsync("/api/bookings", new
        {
            branchId = _fixture.BranchId,
            serviceId = _fixture.ServiceId,
            professionalId = _fixture.ProfessionalId,
            startAt = start,
            clientName = "Juan Perez",
            clientPhone = "12345678"
        });

        Assert.Equal(HttpStatusCode.Created, bookingResponse.StatusCode);
        var created = await bookingResponse.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(created);
        Assert.Equal("confirmed", created.Status);
        Assert.Equal(30, created.DurationMinutes);
        Assert.Equal(5, created.BufferMinutes);
        Assert.Equal(1500m, created.Price);

        using var publicClient = _fixture.Factory.CreateClient();
        var publicView = await publicClient.GetAsync($"/api/bookings/{created.Id}?phone=12345678");
        publicView.EnsureSuccessStatusCode();
        var viewed = await publicView.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.Equal(created.Id, viewed!.Id);

        var wrongPhone = await publicClient.GetAsync($"/api/bookings/{created.Id}?phone=87654321");
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPhone.StatusCode);

        var publicAvailability = await publicClient.GetAsync(
            $"/api/bookings/{created.Id}/availability?phone=12345678&date={date}");
        publicAvailability.EnsureSuccessStatusCode();

        var agendaResponse = await _fixture.Client.GetAsync($"/api/appointments?branchId={_fixture.BranchId}&date={date}");
        agendaResponse.EnsureSuccessStatusCode();
        var agenda = await agendaResponse.Content.ReadFromJsonAsync<List<AppointmentResponse>>();
        Assert.Contains(agenda!, x => x.Id == created.Id);

        var attendedResponse = await _fixture.Client.PostAsync($"/api/appointments/{created.Id}/attended", null);
        attendedResponse.EnsureSuccessStatusCode();
        var attended = await attendedResponse.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.Equal("attended", attended!.Status);
    }

    [Fact]
    public async Task ForeignBranch_Returns404()
    {
        var response = await _fixture.Client.GetAsync($"/api/branches/{_fixture.ForeignBranchId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ConcurrentBooking_SameSlot_OneWinsOneConflicts()
    {
        var date = _fixture.Date.ToString("yyyy-MM-dd");
        var availabilityResponse = await _fixture.Client.GetAsync(
            $"/api/availability?branchId={_fixture.BranchId}&serviceId={_fixture.ServiceId}&professionalId={_fixture.ProfessionalId}&date={date}");
        availabilityResponse.EnsureSuccessStatusCode();
        var availability = await availabilityResponse.Content.ReadFromJsonAsync<AvailabilityResponse>();
        Assert.NotNull(availability);
        Assert.NotEmpty(availability.StartTimes);

        var start = availability.StartTimes[^1];
        var requests = Enumerable.Range(0, 2)
            .Select(index => _fixture.Client.PostAsJsonAsync("/api/bookings", new
            {
                branchId = _fixture.BranchId,
                serviceId = _fixture.ServiceId,
                professionalId = _fixture.ProfessionalId,
                startAt = start,
                clientName = $"Concurrente {index}",
                clientPhone = $"3000000{index}"
            }))
            .ToArray();

        var responses = await Task.WhenAll(requests);
        var statuses = responses.Select(x => (int)x.StatusCode).OrderBy(x => x).ToArray();

        Assert.Equal([201, 409], statuses);
    }
}
