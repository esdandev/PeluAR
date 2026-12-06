using PeluAR.Application.Auth;

namespace PeluAR.Application.Tests.Auth;

public sealed class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_IsValid()
    {
        var result = _validator.Validate(new LoginRequest("admin@peluar.local", "Secret123!"));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "Secret123!")]
    [InlineData("not-an-email", "Secret123!")]
    [InlineData("admin@peluar.local", "")]
    public void Validate_WithInvalidRequest_IsInvalid(string email, string password)
    {
        var result = _validator.Validate(new LoginRequest(email, password));

        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }
}
