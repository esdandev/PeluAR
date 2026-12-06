using PeluAR.Domain.Entities;

namespace PeluAR.Domain.Tests.Entities;

public sealed class AdminUserTests
{
    [Fact]
    public void Constructor_NormalizesEmail()
    {
        var admin = new AdminUser(Guid.NewGuid(), "  Admin@PeluAR.Local ", "hash");

        Assert.Equal("admin@peluar.local", admin.Email);
        Assert.True(admin.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Constructor_RejectsInvalidEmail(string email)
    {
        Assert.Throws<DomainException>(() => { _ = new AdminUser(Guid.NewGuid(), email, "hash"); });
    }

    [Fact]
    public void Constructor_RejectsEmptyPasswordHash()
    {
        Assert.Throws<DomainException>(() => { _ = new AdminUser(Guid.NewGuid(), "admin@peluar.local", ""); });
    }
}
