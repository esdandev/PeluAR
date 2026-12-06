using PeluAR.Domain.Entities;

namespace PeluAR.Domain.Tests.Entities;

public sealed class TimeOffTests
{
    [Fact]
    public void Constructor_ConvertsTimesToUtcAndTrimsReason()
    {
        var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.FromHours(-3));
        var end = start.AddHours(2);

        var timeOff = new TimeOff(Guid.NewGuid(), null, start, end, "  Vacaciones  ");

        Assert.Equal(start.ToUniversalTime(), timeOff.StartAt);
        Assert.Equal(end.ToUniversalTime(), timeOff.EndAt);
        Assert.Equal(TimeSpan.Zero, timeOff.StartAt.Offset);
        Assert.Equal("Vacaciones", timeOff.Reason);
    }

    [Fact]
    public void Constructor_RejectsEndNotAfterStart()
    {
        var start = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);

        Assert.Throws<DomainException>(() =>
        {
            _ = new TimeOff(Guid.NewGuid(), null, start, start);
        });
    }
}
