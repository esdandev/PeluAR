using PeluAR.Application.Appointments;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Tests.Appointments;

public sealed class NoShowServiceTests
{
    private readonly InMemoryRepository<Appointment> _appointments = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly DateTimeOffset _now = new(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task MarkNoShowsAsync_MarksOnlyActiveAppointmentsOlderThanTwoHours()
    {
        var expired = AddAppointment(_now.AddHours(-2).AddMinutes(-1));
        var recent = AddAppointment(_now.AddHours(-1));
        var attended = AddAppointment(_now.AddHours(-3));
        attended.MarkAttended();
        var cancelled = AddAppointment(_now.AddHours(-3));
        cancelled.Cancel();
        var alreadyNoShow = AddAppointment(_now.AddHours(-3));
        alreadyNoShow.MarkNoShow();

        var count = await CreateService().MarkNoShowsAsync();

        Assert.Equal(1, count);
        Assert.Equal(AppointmentStatus.NoShow, expired.Status);
        Assert.Equal(AppointmentStatus.Confirmed, recent.Status);
        Assert.Equal(AppointmentStatus.Attended, attended.Status);
        Assert.Equal(AppointmentStatus.Cancelled, cancelled.Status);
        Assert.Equal(AppointmentStatus.NoShow, alreadyNoShow.Status);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task MarkNoShowsAsync_AtExactlyTwoHours_Marks()
    {
        var appointment = AddAppointment(_now.AddHours(-2));

        var count = await CreateService().MarkNoShowsAsync();

        Assert.Equal(1, count);
        Assert.Equal(AppointmentStatus.NoShow, appointment.Status);
    }

    [Fact]
    public async Task MarkNoShowsAsync_WithOnlyRecent_DoesNotSave()
    {
        AddAppointment(_now.AddMinutes(-30));

        var count = await CreateService().MarkNoShowsAsync();

        Assert.Equal(0, count);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task MarkNoShowsAsync_WithOnlyTerminalStates_DoesNotSave()
    {
        var attended = AddAppointment(_now.AddHours(-3));
        attended.MarkAttended();
        var cancelled = AddAppointment(_now.AddHours(-3));
        cancelled.Cancel();

        var count = await CreateService().MarkNoShowsAsync();

        Assert.Equal(0, count);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private Appointment AddAppointment(DateTimeOffset startAt)
    {
        var appointment = new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            startAt,
            30,
            1500m,
            AppointmentStatus.Confirmed,
            bufferMinutes: 5);

        _appointments.Items.Add(appointment);
        return appointment;
    }

    private NoShowService CreateService()
    {
        return new NoShowService(_appointments, _unitOfWork, new FixedTimeProvider(_now));
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }
}
