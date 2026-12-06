using PeluAR.Application.Appointments;
using PeluAR.Application.Availability;
using PeluAR.Application.Common;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Tests.Appointments;

public sealed class AppointmentLifecycleServiceTests
{
    private readonly InMemoryRepository<Appointment> _appointments = new(x => x.Id);
    private readonly InMemoryRepository<Client> _clients = new(x => x.Id);
    private readonly InMemoryRepository<Service> _services = new(x => x.Id);
    private readonly InMemoryRepository<Professional> _professionals = new(x => x.Id);
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly DateTimeOffset _now = new(2026, 12, 10, 0, 0, 0, TimeSpan.Zero);
    private readonly DateTimeOffset _start = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
    private readonly DateTimeOffset _newStart = new(2026, 12, 15, 13, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task CancelByAdminAsync_CancelsAndSaves()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        var response = await CreateService(new FakeAvailabilityService()).CancelByAdminAsync(appointment.Id);

        Assert.Equal("cancelled", response.Status);
        Assert.Equal(AppointmentStatus.Cancelled, appointment.Status);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task MarkAttendedByAdminAsync_MarksAttended()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        var response = await CreateService(new FakeAvailabilityService()).MarkAttendedByAdminAsync(appointment.Id);

        Assert.Equal("attended", response.Status);
        Assert.Equal(AppointmentStatus.Attended, appointment.Status);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task MarkAttendedByAdminAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var graph = CreateGraph(Guid.NewGuid());
        var appointment = AddAppointment(graph, _start);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(new FakeAvailabilityService()).MarkAttendedByAdminAsync(appointment.Id));
    }

    [Fact]
    public async Task CancelByClientAsync_WhenWindowIsOpen_Cancels()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        var response = await CreateService(new FakeAvailabilityService())
            .CancelByClientAsync(appointment.Id, new ClientCancelAppointmentRequest("12345678"));

        Assert.Equal("cancelled", response.Status);
    }

    [Fact]
    public async Task CancelByClientAsync_WhenWindowIsClosed_ThrowsConflict()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _now.AddHours(23));

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService())
                .CancelByClientAsync(appointment.Id, new ClientCancelAppointmentRequest("12345678")));
    }

    [Fact]
    public async Task CancelByClientAsync_WithWrongPhone_ThrowsUnauthorized()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            CreateService(new FakeAvailabilityService())
                .CancelByClientAsync(appointment.Id, new ClientCancelAppointmentRequest("87654321")));
    }

    [Fact]
    public async Task CancelByAdminAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var graph = CreateGraph(Guid.NewGuid());
        var appointment = AddAppointment(graph, _start);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(new FakeAvailabilityService()).CancelByAdminAsync(appointment.Id));
    }

    [Fact]
    public async Task RescheduleByAdminAsync_UpdatesStartProfessionalAndHistory()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);
        var second = AddProfessional(graph.Branch, "Beto", "22222222");

        var response = await CreateService(new FakeAvailabilityService(_newStart))
            .RescheduleByAdminAsync(appointment.Id, new AdminRescheduleAppointmentRequest(_newStart, second.Professional.Id));

        Assert.Equal(_newStart, response.StartAt);
        Assert.Equal(_newStart, appointment.StartAt);
        Assert.Equal(_newStart.AddMinutes(30), appointment.EndAt);
        Assert.Equal(second.Professional.Id, appointment.ProfessionalId);
        Assert.Equal(30, appointment.DurationMinutes);
        Assert.Equal(1500m, appointment.Price);

        var history = Assert.Single(appointment.History);
        Assert.Equal(_start, history.PreviousStartAt);
        Assert.Equal(graph.Professional.Id, history.PreviousProfessionalId);
        Assert.Equal(1, _unitOfWork.SaveCount);
        Assert.Equal(1, _unitOfWork.CommitCount);
    }

    [Fact]
    public async Task GetRescheduleAvailabilityAsync_UsesAppointmentAndExcludesIt()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);
        var second = AddProfessional(graph.Branch, "Beto", "22222222");
        var availability = new FakeAvailabilityService(_newStart);
        var date = DateOnly.FromDateTime(_start.UtcDateTime);

        var response = await CreateService(availability).GetRescheduleAvailabilityAsync(appointment.Id, date, second.Professional.Id);

        Assert.Equal(_newStart, Assert.Single(response.StartTimes));
        Assert.Equal(date, response.Date);
        Assert.Equal(second.Professional.Id, response.ProfessionalId);
        Assert.Equal(appointment.Id, availability.LastExcludedAppointmentId);
        Assert.Equal(30, availability.LastDurationMinutes);
        Assert.Equal(5, availability.LastBufferMinutes);
    }

    [Fact]
    public async Task GetRescheduleAvailabilityAsync_WithoutDate_ThrowsDomain()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        await Assert.ThrowsAsync<DomainException>(() =>
            CreateService(new FakeAvailabilityService()).GetRescheduleAvailabilityAsync(appointment.Id, default));
    }

    [Fact]
    public async Task GetByClientAsync_WithPhone_ReturnsAppointment()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        var response = await CreateService(new FakeAvailabilityService()).GetByClientAsync(appointment.Id, "12345678");

        Assert.Equal(appointment.Id, response.Id);
        Assert.Equal("Juan Perez", response.ClientName);
        Assert.Equal("confirmed", response.Status);
    }

    [Fact]
    public async Task GetByClientAsync_WithWrongPhone_ThrowsUnauthorized()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            CreateService(new FakeAvailabilityService()).GetByClientAsync(appointment.Id, "87654321"));
    }

    [Fact]
    public async Task GetClientRescheduleAvailabilityAsync_ValidatesPhoneAndExcludesAppointment()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);
        var availability = new FakeAvailabilityService(_newStart);
        var date = DateOnly.FromDateTime(_start.UtcDateTime);

        var response = await CreateService(availability)
            .GetClientRescheduleAvailabilityAsync(appointment.Id, "12345678", date);

        Assert.Equal(_newStart, Assert.Single(response.StartTimes));
        Assert.Equal(appointment.Id, availability.LastExcludedAppointmentId);
        Assert.Equal(30, availability.LastDurationMinutes);
        Assert.Equal(5, availability.LastBufferMinutes);
    }

    [Fact]
    public async Task GetRescheduleAvailabilityAsync_FiltersSlotsThatOverlapAnotherClientAppointment()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);
        var second = new Appointment(
            graph.Branch.Id,
            graph.Client.Id,
            graph.Service.Id,
            graph.Professional.Id,
            _newStart,
            30,
            1500m,
            AppointmentStatus.Confirmed,
            bufferMinutes: 5);
        _appointments.Items.Add(second);
        var availability = new FakeAvailabilityService(_newStart);
        var date = DateOnly.FromDateTime(_newStart.UtcDateTime);

        var response = await CreateService(availability).GetRescheduleAvailabilityAsync(appointment.Id, date);

        Assert.Empty(response.StartTimes);
    }

    [Fact]
    public async Task RescheduleByClientAsync_WhenWindowIsClosed_ThrowsConflict()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _now.AddHours(23));

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService(_newStart))
                .RescheduleByClientAsync(appointment.Id, new ClientRescheduleAppointmentRequest("12345678", _newStart, null)));
    }

    [Fact]
    public async Task RescheduleByClientAsync_WhenStartIsNotAvailable_ThrowsConflict()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService(_newStart.AddMinutes(15)))
                .RescheduleByClientAsync(appointment.Id, new ClientRescheduleAppointmentRequest("12345678", _newStart, null)));
    }

    [Fact]
    public async Task RescheduleByAdminAsync_WhenProfessionalHasOverlap_ThrowsConflict()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);
        var second = AddProfessional(graph.Branch, "Beto", "22222222");
        var otherClient = new Client(_tenantId, "Otro", "33333333");
        _clients.Items.Add(otherClient);
        _appointments.Items.Add(new Appointment(
            graph.Branch.Id, otherClient.Id, graph.Service.Id, second.Professional.Id,
            _newStart, 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5));

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService(_newStart))
                .RescheduleByAdminAsync(appointment.Id, new AdminRescheduleAppointmentRequest(_newStart, second.Professional.Id)));
    }

    [Fact]
    public async Task RescheduleByClientAsync_WhenWindowIsOpen_Reschedules()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);
        var availability = new FakeAvailabilityService(_newStart);

        var response = await CreateService(availability)
            .RescheduleByClientAsync(appointment.Id, new ClientRescheduleAppointmentRequest("12345678", _newStart, null));

        Assert.Equal("confirmed", response.Status);
        Assert.Equal(_newStart, appointment.StartAt);
        Assert.Single(appointment.History);
        Assert.Equal(30, availability.LastDurationMinutes);
        Assert.Equal(5, availability.LastBufferMinutes);
        Assert.Equal(appointment.Id, availability.LastExcludedAppointmentId);
        Assert.Equal(1, _unitOfWork.CommitCount);
    }

    [Fact]
    public async Task RescheduleByClientAsync_WhenClientHasOverlap_ThrowsConflict()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);
        var second = AddProfessional(graph.Branch, "Beto", "22222222");
        _appointments.Items.Add(new Appointment(
            graph.Branch.Id, graph.Client.Id, graph.Service.Id, second.Professional.Id,
            _newStart, 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5));

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService(_newStart))
                .RescheduleByClientAsync(appointment.Id, new ClientRescheduleAppointmentRequest("12345678", _newStart, null)));
    }

    [Fact]
    public async Task RescheduleByAdminAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var graph = CreateGraph(Guid.NewGuid());
        var appointment = AddAppointment(graph, _start);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(new FakeAvailabilityService(_newStart))
                .RescheduleByAdminAsync(appointment.Id, new AdminRescheduleAppointmentRequest(_newStart, null)));
    }

    [Fact]
    public async Task RescheduleByClientAsync_WithWrongPhone_ThrowsUnauthorized()
    {
        var graph = CreateGraph();
        var appointment = AddAppointment(graph, _start);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            CreateService(new FakeAvailabilityService(_newStart))
                .RescheduleByClientAsync(appointment.Id, new ClientRescheduleAppointmentRequest("87654321", _newStart, null)));
    }

    private Graph CreateGraph(Guid? tenantId = null)
    {
        var owner = tenantId ?? _tenantId;
        var branch = new Branch(owner, "Centro");
        var service = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var professional = new Professional(branch.Id, "Ana");
        professional.SetServices([service]);
        var client = new Client(owner, "Juan Perez", "12345678");

        _branches.Items.Add(branch);
        _services.Items.Add(service);
        _professionals.Items.Add(professional);
        _clients.Items.Add(client);

        return new Graph(branch, service, professional, client);
    }

    private Appointment AddAppointment(Graph graph, DateTimeOffset startAt)
    {
        var appointment = new Appointment(
            graph.Branch.Id,
            graph.Client.Id,
            graph.Service.Id,
            graph.Professional.Id,
            startAt,
            30,
            1500m,
            AppointmentStatus.Confirmed,
            bufferMinutes: 5);
        _appointments.Items.Add(appointment);
        return appointment;
    }

    private (Professional Professional, Client Client) AddProfessional(Branch branch, string name, string phone)
    {
        var service = _services.Items.Single(x => x.BranchId == branch.Id);
        var professional = new Professional(branch.Id, name);
        professional.SetServices([service]);
        var client = new Client(branch.TenantId, $"Cliente {name}", phone);
        _professionals.Items.Add(professional);
        _clients.Items.Add(client);
        return (professional, client);
    }

    private AppointmentLifecycleService CreateService(IAvailabilityService availability)
    {
        return new AppointmentLifecycleService(
            _appointments,
            _clients,
            _services,
            _professionals,
            _branches,
            _unitOfWork,
            availability,
            new FakeCurrentTenant(_tenantId),
            new FixedTimeProvider(_now));
    }

    private sealed class FakeAvailabilityService(params DateTimeOffset[] startTimes) : IAvailabilityService
    {
        public Guid? LastExcludedAppointmentId { get; private set; }
        public int? LastDurationMinutes { get; private set; }
        public int? LastBufferMinutes { get; private set; }

        public Task<AvailabilityResponse> GetAsync(AvailabilityQuery query, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new AvailabilityResponse(query.BranchId, query.ServiceId, query.ProfessionalId, query.Date, 30, 5, startTimes));
        }

        public Task<AvailabilityResponse> GetAsync(AvailabilityQuery query, Guid? excludeAppointmentId, int? durationMinutes, int? bufferMinutes, CancellationToken cancellationToken = default)
        {
            LastExcludedAppointmentId = excludeAppointmentId;
            LastDurationMinutes = durationMinutes;
            LastBufferMinutes = bufferMinutes;
            return Task.FromResult(new AvailabilityResponse(query.BranchId, query.ServiceId, query.ProfessionalId, query.Date, durationMinutes ?? 30, bufferMinutes ?? 5, startTimes));
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return now;
        }
    }

    private sealed record Graph(Branch Branch, Service Service, Professional Professional, Client Client);
}
