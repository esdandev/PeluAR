using PeluAR.Application.Notifications;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Tests.Notifications;

public sealed class WhatsAppReminderServiceTests
{
    private readonly InMemoryRepository<Appointment> _appointments = new(x => x.Id);
    private readonly InMemoryRepository<Client> _clients = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly DateTimeOffset _now = new(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task SendDueRemindersAsync_Sends24hReminder()
    {
        var sender = new FakeSender();
        AddAppointment(_now.AddHours(12));

        var count = await CreateService(sender).SendDueRemindersAsync();

        Assert.Equal(1, count);
        Assert.Equal(1, sender.Calls);
        Assert.NotNull(_appointments.Items[0].Reminder24hSentAt);
        Assert.Null(_appointments.Items[0].Reminder5hSentAt);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task SendDueRemindersAsync_Sends5hReminder()
    {
        var sender = new FakeSender();
        AddAppointment(_now.AddHours(3));

        var count = await CreateService(sender).SendDueRemindersAsync();

        Assert.Equal(1, count);
        Assert.NotNull(_appointments.Items[0].Reminder5hSentAt);
        Assert.Null(_appointments.Items[0].Reminder24hSentAt);
    }

    [Fact]
    public async Task SendDueRemindersAsync_DoesNotResend()
    {
        var appointment = AddAppointment(_now.AddHours(12));
        appointment.TryMarkReminder24hSent(_now);
        var sender = new FakeSender();

        var count = await CreateService(sender).SendDueRemindersAsync();

        Assert.Equal(0, count);
        Assert.Equal(0, sender.Calls);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task SendDueRemindersAsync_WhenDisabled_DoesNothing()
    {
        var sender = new FakeSender();
        AddAppointment(_now.AddHours(12));

        var count = await CreateService(sender, new WhatsAppOptions { Enabled = false }).SendDueRemindersAsync();

        Assert.Equal(0, count);
        Assert.Equal(0, sender.Calls);
        Assert.Null(_appointments.Items[0].Reminder24hSentAt);
    }

    [Fact]
    public async Task SendDueRemindersAsync_WhenSenderFails_DoesNotMark()
    {
        var sender = new FakeSender(false);
        AddAppointment(_now.AddHours(12));

        var count = await CreateService(sender).SendDueRemindersAsync();

        Assert.Equal(0, count);
        Assert.Equal(1, sender.Calls);
        Assert.Null(_appointments.Items[0].Reminder24hSentAt);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task SendDueRemindersAsync_SkipsCancelledAndPast()
    {
        var cancelled = AddAppointment(_now.AddHours(3));
        cancelled.Cancel();
        AddAppointment(_now.AddHours(-1));
        var sender = new FakeSender();

        var count = await CreateService(sender).SendDueRemindersAsync();

        Assert.Equal(0, count);
        Assert.Equal(0, sender.Calls);
    }

    private Appointment AddAppointment(DateTimeOffset startAt)
    {
        var client = new Client(Guid.NewGuid(), "Juan", "12345678");
        _clients.Items.Add(client);

        var appointment = new Appointment(
            Guid.NewGuid(),
            client.Id,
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

    private WhatsAppReminderService CreateService(IWhatsAppSender sender, WhatsAppOptions? options = null)
    {
        return new WhatsAppReminderService(
            _appointments,
            _clients,
            _unitOfWork,
            sender,
            options ?? new WhatsAppOptions { Enabled = true },
            new FixedTimeProvider(_now));
    }

    private sealed class FakeSender(bool result = true) : IWhatsAppSender
    {
        public int Calls { get; private set; }

        public Task<bool> SendAsync(string phone, string message, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(result);
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }
}
