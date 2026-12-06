using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PeluAR.Data;
using PeluAR.Domain.Entities;

namespace PeluAR.Api.Infrastructure;

public sealed class AdminSeeder(IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<AdminSeeder> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var email = configuration["Seed:AdminEmail"];
        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Admin seed skipped: Seed:AdminEmail or Seed:AdminPassword is not configured.");
            return;
        }

        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();

        try
        {
            if (!await context.Database.CanConnectAsync(cancellationToken))
            {
                logger.LogWarning("Admin seed skipped: database is unreachable.");
                return;
            }

            if (await context.AdminUsers.AnyAsync(cancellationToken)) return;

            var tenantName = configuration["Seed:TenantName"] ?? "PeluAR";
            var branchName = configuration["Seed:BranchName"] ?? "Casa Central";

            var tenant = await context.Tenants.FirstOrDefaultAsync(cancellationToken);
            if (tenant is null)
            {
                tenant = new Tenant(tenantName);
                context.Tenants.Add(tenant);
            }

            var branch = await context.Branches.FirstOrDefaultAsync(x => x.TenantId == tenant.Id, cancellationToken);
            if (branch is null)
            {
                branch = new Branch(tenant.Id, branchName);
                context.Branches.Add(branch);
            }

            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AdminUser>>();
            var passwordHash = hasher.HashPassword(new AdminUser(tenant.Id, email, "pending"), password);
            context.AdminUsers.Add(new AdminUser(tenant.Id, email, passwordHash));

            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeded tenant {Tenant}, branch {Branch} and admin {Email}.", tenant.Name, branch.Name, email);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Admin seed failed; the API will start without seeding.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
