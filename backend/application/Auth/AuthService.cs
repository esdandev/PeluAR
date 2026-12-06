using Microsoft.AspNetCore.Identity;
using PeluAR.Application.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Auth;

public sealed class AuthService(IRepository<AdminUser> admins, IPasswordHasher<AdminUser> passwordHasher, IJwtTokenService tokens) : IAuthService
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (email.Length == 0 || string.IsNullOrEmpty(request.Password)) return null;

        var matches = await admins.ListAsync(x => x.Email == email && x.IsActive, cancellationToken);
        var admin = matches.SingleOrDefault();
        if (admin is null) return null;

        var verification = passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed) return null;

        var token = tokens.Issue(admin);
        return new LoginResponse(token.Token, token.ExpiresAt, admin.Email, admin.TenantId);
    }
}
