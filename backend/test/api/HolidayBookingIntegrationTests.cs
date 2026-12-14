using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PeluAR.Api.Tests.Infrastructure;
using PeluAR.Application.Appointments;
using PeluAR.Application.Availability;
using PeluAR.Application.Common;

namespace PeluAR.Api.Tests;

public sealed class HolidayBookingIntegrationTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task Holidays_BlockBookingAndRescheduling_ProviderFailureReturns503()
    {
        var provider = new TestHolidayProvider(fixture.Date);
        using var factory = fixture.Factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IHolidayProvider>();
            services.AddSingleton<IHolidayProvider>(provider);
        }));
        using var client = factory.CreateClient();
        var holidayDate = fixture.Date;
        var regularDate = holidayDate.AddDays(7);
        string AvailabilityUrl(DateOnly date) => $"/api/availability?branchId={fixture.BranchId}&serviceId={fixture.ServiceId}&professionalId={fixture.ProfessionalId}&date={date:yyyy-MM-dd}";
        object Booking(DateTimeOffset start, string phone) => new { branchId = fixture.BranchId, serviceId = fixture.ServiceId, professionalId = fixture.ProfessionalId, startAt = start, clientName = "Test Client", clientPhone = phone };

        var holidayResponse = await client.GetAsync(AvailabilityUrl(holidayDate));
        holidayResponse.EnsureSuccessStatusCode();
        Assert.Empty((await holidayResponse.Content.ReadFromJsonAsync<AvailabilityResponse>())!.StartTimes);

        var regularResponse = await client.GetAsync(AvailabilityUrl(regularDate));
        regularResponse.EnsureSuccessStatusCode();
        var regularStart = (await regularResponse.Content.ReadFromJsonAsync<AvailabilityResponse>())!.StartTimes[0];
        var booking = await client.PostAsJsonAsync("/api/bookings", Booking(regularStart, "40007777"));
        Assert.Equal(HttpStatusCode.Created, booking.StatusCode);
        var created = (await booking.Content.ReadFromJsonAsync<AppointmentResponse>())!;

        var holidayStart = SalonTime.ToUtc(holidayDate, new TimeOnly(9, 0));
        var rejectedBooking = await client.PostAsJsonAsync("/api/bookings", Booking(holidayStart, "40008888"));
        Assert.Equal(HttpStatusCode.Conflict, rejectedBooking.StatusCode);
        var rejectedReschedule = await client.PostAsJsonAsync($"/api/bookings/{created.Id}/reschedule", new { phone = "40007777", startAt = holidayStart, professionalId = fixture.ProfessionalId });
        Assert.Equal(HttpStatusCode.Conflict, rejectedReschedule.StatusCode);

        provider.Fail = true;
        var unavailable = await client.GetAsync(AvailabilityUrl(regularDate));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, unavailable.StatusCode);
        Assert.Equal("application/problem+json", unavailable.Content.Headers.ContentType?.MediaType);
    }

    private sealed class TestHolidayProvider(DateOnly date) : IHolidayProvider
    {
        public bool Fail { get; set; }
        public Task<IReadOnlyList<Holiday>> GetAsync(int year, CancellationToken cancellationToken = default)
        {
            if (Fail) throw new HolidayProviderException(new HttpRequestException());
            IReadOnlyList<Holiday> holidays = [new Holiday(date, "Feriado", "inamovible")];
            return Task.FromResult(holidays);
        }
    }
}
