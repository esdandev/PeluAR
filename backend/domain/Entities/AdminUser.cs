namespace PeluAR.Domain.Entities;

public sealed class AdminUser
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid TenantId { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public bool IsActive { get; private set; } = true;

    public AdminUser(Guid tenantId, string email, string passwordHash)
    {
        TenantId = Guard.NotEmpty(tenantId, nameof(tenantId));
        Email = Guard.NotEmpty(email, nameof(email)).ToLowerInvariant();
        if (!Email.Contains('@')) throw new DomainException("Email is invalid.");
        PasswordHash = Guard.NotEmpty(passwordHash, nameof(passwordHash));
    }
}
