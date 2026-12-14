using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using PeluAR.Api.Tests.Infrastructure;
using PeluAR.Application.Schedules;
using PeluAR.Data;
using PeluAR.Domain.Entities;

namespace PeluAR.Api.Tests;

public sealed class ProfessionalSchedulesTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task ReplaceSchedules_RejectsMissingDataAndOtherTenant()
    {
        var endpoint = $"/api/professionals/{fixture.ProfessionalId}/schedules";
        Assert.Equal(HttpStatusCode.BadRequest, (await fixture.Client.PutAsJsonAsync(endpoint, new { schedules = (object?)null })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await fixture.Client.PutAsJsonAsync(endpoint, new { schedules = new object?[] { null } })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await fixture.Client.PutAsJsonAsync(endpoint, new { schedules = new[] { new { dayOfWeek = "Monday", endTime = "12:00" } } })).StatusCode);

        using var scope = fixture.Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();
        var foreign = new Professional(fixture.ForeignBranchId, "Otro");
        context.Professionals.Add(foreign);
        await context.SaveChangesAsync();
        var response = await fixture.Client.PutAsJsonAsync($"/api/professionals/{foreign.Id}/schedules", new { schedules = Array.Empty<object>() });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ReplaceSchedules_ValidatesBeforeReplacingAndKeepsOtherSchedules()
    {
        var endpoint = $"/api/professionals/{fixture.ProfessionalId}/schedules";
        var invalid = await fixture.Client.PutAsJsonAsync(endpoint, new { schedules = new[] {
            new { dayOfWeek = "Monday", startTime = "09:00", endTime = "12:00" },
            new { dayOfWeek = "Monday", startTime = "11:00", endTime = "13:00" }
        } });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var existing = await fixture.Client.GetFromJsonAsync<List<ScheduleResponse>>($"/api/schedules?branchId={fixture.BranchId}");
        Assert.Equal(2, existing!.Count);

        var response = await fixture.Client.PutAsJsonAsync(endpoint, new { schedules = new[] {
            new { dayOfWeek = "Monday", startTime = "10:00", endTime = "12:00" },
            new { dayOfWeek = "Tuesday", startTime = "13:00", endTime = "17:00" }
        } });
        response.EnsureSuccessStatusCode();
        var updated = await fixture.Client.GetFromJsonAsync<List<ScheduleResponse>>($"/api/schedules?branchId={fixture.BranchId}");
        Assert.Equal(3, updated!.Count);
        Assert.Single(updated, x => x.ProfessionalId is null);
        Assert.Equal(2, updated.Count(x => x.ProfessionalId == fixture.ProfessionalId));
    }
}
