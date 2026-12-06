namespace PeluAR.Application.Auth;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 480;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Issuer)) throw new InvalidOperationException("Jwt:Issuer is required.");
        if (string.IsNullOrWhiteSpace(Audience)) throw new InvalidOperationException("Jwt:Audience is required.");
        if (string.IsNullOrWhiteSpace(Key) || System.Text.Encoding.UTF8.GetByteCount(Key) < 32)
            throw new InvalidOperationException("Jwt:Key must have at least 32 bytes.");
        if (ExpiryMinutes <= 0) throw new InvalidOperationException("Jwt:ExpiryMinutes must be greater than zero.");
    }
}
