using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Domain.Tests.Entities;

public sealed class AppointmentTests
{
    private static readonly DateTimeOffset BaseStart = new(2026, 12, 10, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Constructor_ComputesEndAtFromDurationAndFreezesPrice()
    {
        var appointment = CreateAppointment();

        Assert.Equal(BaseStart, appointment.StartAt);
        Assert.Equal(BaseStart.AddMinutes(30), appointment.EndAt);
        Assert.Equal(30, appointment.DurationMinutes);
        Assert.Equal(1500m, appointment.Price);
        Assert.Equal(AppointmentStatus.Scheduled, appointment.Status);
    }

    [Fact]
    public void Constructor_AllowsConfirmedAsInitialStatus()
    {
        var appointment = CreateAppointment(AppointmentStatus.Confirmed);

        Assert.Equal(AppointmentStatus.Confirmed, appointment.Status);
    }

    [Theory]
    [InlineData(AppointmentStatus.Attended)]
    [InlineData(AppointmentStatus.Cancelled)]
    [InlineData(AppointmentStatus.NoShow)]
    public void Constructor_RejectsFinalInitialStatus(AppointmentStatus status)
    {
        Assert.Throws<DomainException>(() => { _ = CreateAppointment(status); });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_RejectsNonPositiveDuration(int durationMinutes)
    {
        Assert.Throws<DomainException>(() =>
        {
            _ = new Appointment(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), BaseStart, durationMinutes, 1500m);
        });
    }

    [Fact]
    public void Confirm_FromScheduled_ChangesToConfirmed()
    {
        var appointment = CreateAppointment();

        appointment.Confirm();

        Assert.Equal(AppointmentStatus.Confirmed, appointment.Status);
    }

    [Fact]
    public void MarkAttended_FromScheduled_Throws()
    {
        var appointment = CreateAppointment();

        Assert.Throws<DomainException>(appointment.MarkAttended);
    }

    [Fact]
    public void MarkAttended_FromConfirmed_ChangesToAttended()
    {
        var appointment = CreateAppointment(AppointmentStatus.Confirmed);

        appointment.MarkAttended();

        Assert.Equal(AppointmentStatus.Attended, appointment.Status);
    }

    [Fact]
    public void Cancel_FromConfirmed_ChangesToCancelled()
    {
        var appointment = CreateAppointment(AppointmentStatus.Confirmed);

        appointment.Cancel();

        Assert.Equal(AppointmentStatus.Cancelled, appointment.Status);
    }

    [Fact]
    public void Cancel_FromAttended_Throws()
    {
        var appointment = CreateAppointment(AppointmentStatus.Confirmed);
        appointment.MarkAttended();

        Assert.Throws<DomainException>(appointment.Cancel);
    }

    [Fact]
    public void MarkNoShow_FromScheduled_ChangesToNoShow()
    {
        var appointment = CreateAppointment();

        appointment.MarkNoShow();

        Assert.Equal(AppointmentStatus.NoShow, appointment.Status);
    }

    [Fact]
    public void TryMarkReminder24hSent_MarksOnlyOnce()
    {
        var appointment = CreateAppointment();
        var sentAt = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.FromHours(-3));

        var first = appointment.TryMarkReminder24hSent(sentAt);
        var second = appointment.TryMarkReminder24hSent(sentAt.AddMinutes(5));

        Assert.True(first);
        Assert.False(second);
        Assert.Equal(sentAt.ToUniversalTime(), appointment.Reminder24hSentAt);
    }

    [Fact]
    public void TryMarkReminder5hSent_MarksOnlyOnce()
    {
        var appointment = CreateAppointment();
        var sentAt = new DateTimeOffset(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);

        var first = appointment.TryMarkReminder5hSent(sentAt);
        var second = appointment.TryMarkReminder5hSent(sentAt.AddMinutes(5));

        Assert.True(first);
        Assert.False(second);
        Assert.Equal(sentAt, appointment.Reminder5hSentAt);
    }

    [Fact]
    public void Reschedule_UpdatesTimeAndProfessionalAndAddsHistory()
    {
        var appointment = CreateAppointment(AppointmentStatus.Confirmed);
        appointment.TryMarkReminder24hSent(BaseStart.AddHours(-24));
        appointment.TryMarkReminder5hSent(BaseStart.AddHours(-5));
        var previousProfessionalId = appointment.ProfessionalId;
        var newStart = BaseStart.AddDays(1).AddHours(2);
        var newProfessionalId = Guid.NewGuid();
        var changedAt = BaseStart.AddHours(-1);

        appointment.Reschedule(newStart, newProfessionalId, changedAt);

        Assert.Equal(newStart, appointment.StartAt);
        Assert.Equal(newStart.AddMinutes(30), appointment.EndAt);
        Assert.Equal(newProfessionalId, appointment.ProfessionalId);
        Assert.Equal(30, appointment.DurationMinutes);
        Assert.Equal(1500m, appointment.Price);
        Assert.Null(appointment.Reminder24hSentAt);
        Assert.Null(appointment.Reminder5hSentAt);

        var history = Assert.Single(appointment.History);
        Assert.Equal(BaseStart, history.PreviousStartAt);
        Assert.Equal(BaseStart.AddMinutes(30), history.PreviousEndAt);
        Assert.Equal(previousProfessionalId, history.PreviousProfessionalId);
        Assert.Equal(changedAt, history.ChangedAt);
    }

    [Fact]
    public void Reschedule_FromCancelled_Throws()
    {
        var appointment = CreateAppointment();
        appointment.Cancel();

        Assert.Throws<DomainException>(() => appointment.Reschedule(BaseStart.AddDays(1), Guid.NewGuid(), BaseStart));
    }

    [Fact]
    public void Reschedule_WithEmptyProfessional_Throws()
    {
        var appointment = CreateAppointment();

        Assert.Throws<DomainException>(() => appointment.Reschedule(BaseStart.AddDays(1), Guid.Empty, BaseStart));
    }

    private static Appointment CreateAppointment(AppointmentStatus status = AppointmentStatus.Scheduled)
    {
        return new Appointment(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), BaseStart, 30, 1500m, status);
    }
}
