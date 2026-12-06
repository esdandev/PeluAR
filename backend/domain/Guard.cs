namespace PeluAR.Domain;

internal static class Guard
{
    public static Guid NotEmpty(Guid value, string field)
    {
        if (value == Guid.Empty) throw new DomainException($"{field} is required.");
        return value;
    }

    public static string NotEmpty(string? value, string field)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed)) throw new DomainException($"{field} is required.");
        return trimmed;
    }

    public static int Positive(int value, string field)
    {
        if (value <= 0) throw new DomainException($"{field} must be greater than zero.");
        return value;
    }

    public static decimal NotNegative(decimal value, string field)
    {
        if (value < 0) throw new DomainException($"{field} cannot be negative.");
        return value;
    }
}
