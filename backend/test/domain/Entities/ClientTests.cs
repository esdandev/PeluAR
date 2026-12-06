using PeluAR.Domain.Entities;

namespace PeluAR.Domain.Tests.Entities;

public sealed class ClientTests
{
    [Theory]
    [InlineData("+54 9 11 1234-5678", "5491112345678")]
    [InlineData("(011) 1234.5678", "01112345678")]
    [InlineData(" 011 15 2222 3333 ", "0111522223333")]
    public void Constructor_NormalizesPhone(string phone, string expected)
    {
        var client = new Client(Guid.NewGuid(), "Ana Perez", phone);

        Assert.Equal(expected, client.Phone);
    }

    [Fact]
    public void Constructor_NormalizesPlusAndNoPlusToSamePhone()
    {
        var withPlus = new Client(Guid.NewGuid(), "Ana Perez", "+54 9 11 1234-5678");
        var withoutPlus = new Client(Guid.NewGuid(), "Ana Perez", "54 9 11 1234-5678");

        Assert.Equal(withPlus.Phone, withoutPlus.Phone);
    }

    [Fact]
    public void Constructor_TrimsNameAndNotes()
    {
        var client = new Client(Guid.NewGuid(), "  Ana Perez  ", "+54 9 11 1234-5678", "  Cliente frecuente  ");

        Assert.Equal("Ana Perez", client.FullName);
        Assert.Equal("Cliente frecuente", client.Notes);
    }

    [Theory]
    [InlineData("", "+5491112345678")]
    [InlineData("Ana Perez", "")]
    [InlineData("Ana Perez", "sin numeros")]
    [InlineData("Ana Perez", "+")]
    public void Constructor_RejectsMissingNameOrPhone(string fullName, string phone)
    {
        Assert.Throws<DomainException>(() => { _ = new Client(Guid.NewGuid(), fullName, phone); });
    }

    [Fact]
    public void UpdateDetails_NormalizesPhoneAndTrimsNotes()
    {
        var client = new Client(Guid.NewGuid(), "Ana Perez", "12345678");

        client.UpdateDetails("  Ana Gomez  ", "(011) 1234.5678", "  Cliente frecuente  ");

        Assert.Equal("Ana Gomez", client.FullName);
        Assert.Equal("01112345678", client.Phone);
        Assert.Equal("Cliente frecuente", client.Notes);
    }

    [Fact]
    public void UpdateDetails_RejectsInvalidPhone()
    {
        var client = new Client(Guid.NewGuid(), "Ana Perez", "12345678");

        Assert.Throws<DomainException>(() => client.UpdateDetails("Ana Perez", "+", null));
    }
}
