namespace PeluAR.Domain.Entities;

public sealed class Client
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid TenantId { get; private set; }
    public string FullName { get; private set; }
    public string Phone { get; private set; }
    public string? Notes { get; private set; }

    public Client(Guid tenantId, string fullName, string phone, string? notes = null)
    {
        TenantId = Guard.NotEmpty(tenantId, nameof(tenantId));
        FullName = Guard.NotEmpty(fullName, nameof(fullName));
        Phone = NormalizePhone(phone);
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }

    public void UpdateDetails(string fullName, string phone, string? notes)
    {
        var name = Guard.NotEmpty(fullName, nameof(fullName));
        var normalizedPhone = NormalizePhone(phone);
        var normalizedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

        FullName = name;
        Phone = normalizedPhone;
        Notes = normalizedNotes;
    }

    public static string NormalizePhone(string phone)
    {
        var value = Guard.NotEmpty(phone, nameof(phone));
        var digits = new string(value.Where(c => c is >= '0' and <= '9').ToArray());
        if (digits.Length == 0) throw new DomainException("Phone must contain digits.");
        return digits;
    }
}
