using Microsoft.AspNetCore.Identity;
using PeluAR.Application.Auth;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.Auth;

public sealed class AuthServiceTests
{
    private readonly PasswordHasher<AdminUser> _hasher = new();
    private readonly InMemoryRepository<AdminUser> _admins = new();
    private readonly FakeTokenService _tokens = new();

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsToken()
    {
        var tenantId = Guid.NewGuid();
        var admin = CreateAdmin(tenantId, "admin@peluar.local", "Secret123!");
        await _admins.AddAsync(admin);
        var service = new AuthService(_admins, _hasher, _tokens);

        var response = await service.LoginAsync(new LoginRequest("ADMIN@peluar.local", "Secret123!"));

        Assert.NotNull(response);
        Assert.Equal("issued-token", response.Token);
        Assert.Equal(admin.Email, response.Email);
        Assert.Equal(tenantId, response.TenantId);
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ReturnsNull()
    {
        await _admins.AddAsync(CreateAdmin(Guid.NewGuid(), "admin@peluar.local", "Secret123!"));
        var service = new AuthService(_admins, _hasher, _tokens);

        var response = await service.LoginAsync(new LoginRequest("admin@peluar.local", "wrong"));

        Assert.Null(response);
    }

    [Fact]
    public async Task LoginAsync_WithUnknownEmail_ReturnsNull()
    {
        var service = new AuthService(_admins, _hasher, _tokens);

        var response = await service.LoginAsync(new LoginRequest("nobody@peluar.local", "Secret123!"));

        Assert.Null(response);
    }

    [Fact]
    public async Task LoginAsync_WithNullEmail_ReturnsNull()
    {
        var service = new AuthService(_admins, _hasher, _tokens);

        var response = await service.LoginAsync(new LoginRequest(null!, "Secret123!"));

        Assert.Null(response);
    }

    private AdminUser CreateAdmin(Guid tenantId, string email, string password)
    {
        var seed = new AdminUser(tenantId, email, "pending");
        return new AdminUser(tenantId, email, _hasher.HashPassword(seed, password));
    }

    private sealed class FakeTokenService : IJwtTokenService
    {
        public IssuedToken Issue(AdminUser admin)
        {
            return new IssuedToken("issued-token", new DateTimeOffset(2026, 12, 10, 10, 0, 0, TimeSpan.Zero));
        }
    }
}
