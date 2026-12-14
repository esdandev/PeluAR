using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PeluAR.Api.Tests.Infrastructure;
using PeluAR.Application.Auth;
using PeluAR.Application.Common;
using PeluAR.Data;
using PeluAR.Domain.Entities;

namespace PeluAR.Api.Tests.Infrastructure;

public sealed class ApiFixture : IAsyncLifetime
{
    public ApiFactory Factory { get; private set; } = null!;
    public HttpClient Client { get; private set; } = null!;
    public Guid BranchId { get; private set; }
    public Guid ServiceId { get; private set; }
    public Guid ProfessionalId { get; private set; }
    public Guid ForeignBranchId { get; private set; }
    public DateOnly Date { get; private set; }
    public string Token { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        Factory = new ApiFactory();
        Client = Factory.CreateClient();

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();
        Assert.Empty(await context.Database.GetPendingMigrationsAsync());
        Assert.NotEmpty(await context.Database.GetAppliedMigrationsAsync());

        var tenant = new Tenant("PeluAR");
        var branch = new Branch(tenant.Id, "Centro");
        var service = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var professional = new Professional(branch.Id, "Ana");
        professional.SetServices([service]);
        var foreignTenant = new Tenant("Otra");
        var foreignBranch = new Branch(foreignTenant.Id, "Otra");

        Date = SalonTime.ToLocalDate(DateTimeOffset.UtcNow.AddDays(14));
        var schedules = new[]
        {
            new Schedule(branch.Id, null, Date.DayOfWeek, new TimeOnly(9, 0), new TimeOnly(18, 0)),
            new Schedule(branch.Id, professional.Id, Date.DayOfWeek, new TimeOnly(9, 0), new TimeOnly(12, 0))
        };

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AdminUser>>();
        var seedAdmin = new AdminUser(tenant.Id, ApiFactory.TestEmail, "pending");
        var admin = new AdminUser(tenant.Id, ApiFactory.TestEmail, hasher.HashPassword(seedAdmin, ApiFactory.TestPassword));

        context.AddRange(tenant, branch, service, professional, foreignTenant, foreignBranch, admin);
        context.AddRange(schedules);
        await context.SaveChangesAsync();

        BranchId = branch.Id;
        ServiceId = service.Id;
        ProfessionalId = professional.Id;
        ForeignBranchId = foreignBranch.Id;

        var login = await Client.PostAsJsonAsync("/api/auth/login", new { email = ApiFactory.TestEmail, password = ApiFactory.TestPassword });
        login.EnsureSuccessStatusCode();
        var body = await login.Content.ReadFromJsonAsync<LoginResponse>();
        Token = body!.Token;
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
    }

    public Task DisposeAsync()
    {
        Client.Dispose();
        Factory.Dispose();
        return Task.CompletedTask;
    }
}
