using PeluAR.Domain.Entities;

namespace PeluAR.Domain.Tests.Entities;

public sealed class ScheduleTests
{
    [Fact]
    public void Constructor_SupportsBranchAndProfessionalScope()
    {
        var branchId = Guid.NewGuid();
        var branchSchedule = new Schedule(branchId, null, DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(18, 0));
        var professionalSchedule = new Schedule(branchId, Guid.NewGuid(), DayOfWeek.Tuesday, new TimeOnly(10, 0), new TimeOnly(16, 0));

        Assert.Null(branchSchedule.ProfessionalId);
        Assert.NotNull(professionalSchedule.ProfessionalId);
    }

    [Theory]
    [InlineData(10, 0, 10, 0)]
    [InlineData(11, 0, 10, 0)]
    public void Constructor_RejectsStartAtOrAfterEndTime(int startHour, int startMinute, int endHour, int endMinute)
    {
        Assert.Throws<DomainException>(() =>
        {
            _ = new Schedule(Guid.NewGuid(), null, DayOfWeek.Monday, new TimeOnly(startHour, startMinute), new TimeOnly(endHour, endMinute));
        });
    }
}
