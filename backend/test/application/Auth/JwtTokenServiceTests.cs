using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using PeluAR.Application.Auth;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.Auth;

public sealed class JwtTokenServiceTests
{
    [Fact]
    public void Issue_ContainsAdminClaimsAndExpiry()
    {
        var now = new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.Zero);
        var options = new JwtOptions
        {
            Issuer = "PeluAR",
            Audience = "PeluAR.Dashboard",
            Key = "01234567890123456789012345678901",
            ExpiryMinutes = 60
        };
        var admin = new AdminUser(Guid.NewGuid(), "admin@peluar.local", "hash");
        var service = new JwtTokenService(options, new FixedTimeProvider(now));

        var issued = service.Issue(admin);
        var token = new JsonWebToken(issued.Token);
        var role = token.Claims.Single(x => x.Type == ClaimTypes.Role || x.Type == "role").Value;

        Assert.Equal(admin.Id.ToString(), token.Subject);
        Assert.Equal(admin.Email, token.GetClaim("email").Value);
        Assert.Equal("admin", role);
        Assert.Equal(admin.TenantId.ToString(), token.GetClaim("tenant_id").Value);
        Assert.Equal(now.AddMinutes(60), issued.ExpiresAt);
        Assert.Equal("PeluAR", token.Issuer);
        Assert.Contains("PeluAR.Dashboard", token.Audiences);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }
}
