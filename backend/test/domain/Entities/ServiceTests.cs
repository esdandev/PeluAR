using PeluAR.Domain.Entities;

namespace PeluAR.Domain.Tests.Entities;

public sealed class ServiceTests
{
    private static readonly Guid BranchId = Guid.NewGuid();

    [Fact]
    public void Constructor_TrimsNameAndStoresValues()
    {
        var service = new Service(BranchId, "  Corte  ", 30, 5, 1500m);

        Assert.Equal("Corte", service.Name);
        Assert.Equal(30, service.DurationMinutes);
        Assert.Equal(5, service.BufferMinutes);
        Assert.Equal(1500m, service.Price);
        Assert.True(service.IsActive);
    }

    [Fact]
    public void Constructor_AllowsZeroBuffer()
    {
        var service = new Service(BranchId, "Corte", 30, 0, 1500m);

        Assert.Equal(0, service.BufferMinutes);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(11)]
    public void Constructor_RejectsBufferOutsideAllowedRange(int bufferMinutes)
    {
        Assert.Throws<DomainException>(() => { _ = new Service(BranchId, "Corte", 30, bufferMinutes, 1500m); });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositiveDuration(int durationMinutes)
    {
        Assert.Throws<DomainException>(() => { _ = new Service(BranchId, "Corte", durationMinutes, 5, 1500m); });
    }

    [Fact]
    public void Constructor_RejectsNegativePrice()
    {
        Assert.Throws<DomainException>(() => { _ = new Service(BranchId, "Corte", 30, 5, -1m); });
    }

    [Fact]
    public void UpdateDetails_UpdatesValuesAndStatus()
    {
        var service = new Service(BranchId, "Corte", 30, 5, 1500m);

        service.UpdateDetails("  Barba  ", 20, 0, 800m, false);

        Assert.Equal("Barba", service.Name);
        Assert.Equal(20, service.DurationMinutes);
        Assert.Equal(0, service.BufferMinutes);
        Assert.Equal(800m, service.Price);
        Assert.False(service.IsActive);
    }

    [Fact]
    public void UpdateDetails_RejectsInvalidBuffer()
    {
        var service = new Service(BranchId, "Corte", 30, 5, 1500m);

        Assert.Throws<DomainException>(() => service.UpdateDetails("Corte", 30, 3, 1500m, true));
    }
}
