using PeluAR.Application.Appointments;
using PeluAR.Application.Availability;
using PeluAR.Application.Common;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Tests.Appointments;

public sealed class AppointmentBookingServiceTests
{
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly InMemoryRepository<Service> _services = new(x => x.Id);
    private readonly InMemoryRepository<Professional> _professionals = new(x => x.Id);
    private readonly InMemoryRepository<Client> _clients = new(x => x.Id);
    private readonly InMemoryRepository<Appointment> _appointments = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly DateTimeOffset _now = new(2026, 12, 10, 0, 0, 0, TimeSpan.Zero);
    private readonly DateTimeOffset _start = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task BookOnlineAsync_CreatesConfirmedAppointmentWithFrozenValues()
    {
        var (branch, service, professional) = Seed();

        var response = await CreateService(new FakeAvailabilityService(_start))
            .BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, _start, "  Juan Perez  ", "+54 9 11 1234-5678"));

        Assert.Equal("confirmed", response.Status);
        Assert.Equal("Juan Perez", response.ClientName);
        Assert.Equal("5491112345678", response.ClientPhone);
        Assert.Equal(30, response.DurationMinutes);
        Assert.Equal(5, response.BufferMinutes);
        Assert.Equal(1500m, response.Price);
        Assert.Single(_clients.Items);
        Assert.Single(_appointments.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
        Assert.Equal(1, _unitOfWork.CommitCount);
    }

    [Fact]
    public async Task BookOnlineAsync_ReusesClientByNormalizedPhone()
    {
        var (branch, service, professional) = Seed();
        var existing = new Client(_tenantId, "Juan", "+54 9 11 1234-5678");
        _clients.Items.Add(existing);

        var response = await CreateService(new FakeAvailabilityService(_start))
            .BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, _start, "Otro Nombre", "54 9 11 1234 5678"));

        Assert.Single(_clients.Items);
        Assert.Equal(existing.Id, response.ClientId);
        Assert.Equal("Otro Nombre", response.ClientName);
        Assert.Equal("5491112345678", response.ClientPhone);
    }

    [Fact]
    public async Task BookOnlineAsync_WhenStartIsNotAvailable_ThrowsConflict()
    {
        var (branch, service, professional) = Seed();
        var otherStart = _start.AddMinutes(15);

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService(otherStart))
                .BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, _start, "Juan", "12345678")));
    }

    [Fact]
    public async Task BookOnlineAsync_WhenStartIsInThePast_ThrowsConflict()
    {
        var (branch, service, professional) = Seed();
        var pastStart = _now.AddMinutes(-1);

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService(pastStart))
                .BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, pastStart, "Juan", "12345678")));
    }

    [Fact]
    public async Task BookOnlineAsync_WhenProfessionalHasOverlap_ThrowsConflict()
    {
        var (branch, service, professional) = Seed();
        var existingClient = new Client(_tenantId, "Otro", "87654321");
        _clients.Items.Add(existingClient);
        _appointments.Items.Add(new Appointment(branch.Id, existingClient.Id, service.Id, professional.Id, _start, 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5));

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService(_start))
                .BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, _start, "Juan", "12345678")));
    }

    [Fact]
    public async Task BookOnlineAsync_WhenClientHasOverlapWithAnotherProfessional_ThrowsConflict()
    {
        var (branch, service, professional) = Seed();
        var secondProfessional = new Professional(branch.Id, "Beto");
        secondProfessional.SetServices([service]);
        _professionals.Items.Add(secondProfessional);
        var existingClient = new Client(_tenantId, "Juan", "12345678");
        _clients.Items.Add(existingClient);
        _appointments.Items.Add(new Appointment(branch.Id, existingClient.Id, service.Id, secondProfessional.Id, _start, 30, 1500m, AppointmentStatus.Confirmed, bufferMinutes: 5));

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService(new FakeAvailabilityService(_start))
                .BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, _start, "Juan", "12345678")));
    }

    [Fact]
    public async Task BookOnlineAsync_WithInactiveService_ThrowsNotFound()
    {
        var (branch, service, professional) = Seed();
        service.UpdateDetails(service.Name, service.DurationMinutes, service.BufferMinutes, service.Price, false);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(new FakeAvailabilityService(_start))
                .BookOnlineAsync(new CreateOnlineAppointmentRequest(branch.Id, service.Id, professional.Id, _start, "Juan", "12345678")));
    }

    [Fact]
    public async Task BookManualAsync_CreatesConfirmedAppointmentForCurrentTenant()
    {
        var (branch, service, professional) = Seed();

        var response = await CreateService(new FakeAvailabilityService(_start))
            .BookManualAsync(new CreateManualAppointmentRequest(branch.Id, service.Id, professional.Id, _start, null, "Juan", "12345678"));

        Assert.Equal("confirmed", response.Status);
        Assert.Equal("Juan", response.ClientName);
        Assert.Single(_clients.Items);
        Assert.Single(_appointments.Items);
        Assert.Equal(1, _unitOfWork.CommitCount);
    }

    [Fact]
    public async Task BookManualAsync_WithClientId_ReusesExistingClient()
    {
        var (branch, service, professional) = Seed();
        var existing = new Client(_tenantId, "Juan", "12345678");
        _clients.Items.Add(existing);

        var response = await CreateService(new FakeAvailabilityService(_start))
            .BookManualAsync(new CreateManualAppointmentRequest(branch.Id, service.Id, professional.Id, _start, existing.Id, null, null));

        Assert.Single(_clients.Items);
        Assert.Equal(existing.Id, response.ClientId);
        Assert.Equal("Juan", response.ClientName);
    }

    [Fact]
    public async Task BookManualAsync_WithForeignBranch_ThrowsNotFound()
    {
        Seed();
        var foreignBranch = new Branch(Guid.NewGuid(), "Otra");
        var foreignService = new Service(foreignBranch.Id, "Corte", 30, 5, 1500m);
        var foreignProfessional = new Professional(foreignBranch.Id, "Beto");
        foreignProfessional.SetServices([foreignService]);
        _branches.Items.Add(foreignBranch);
        _services.Items.Add(foreignService);
        _professionals.Items.Add(foreignProfessional);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(new FakeAvailabilityService(_start))
                .BookManualAsync(new CreateManualAppointmentRequest(foreignBranch.Id, foreignService.Id, foreignProfessional.Id, _start, null, "Juan", "12345678")));
    }

    [Fact]
    public async Task BookManualAsync_WithForeignClient_ThrowsNotFound()
    {
        var (branch, service, professional) = Seed();
        var foreignClient = new Client(Guid.NewGuid(), "Ajeno", "87654321");
        _clients.Items.Add(foreignClient);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(new FakeAvailabilityService(_start))
                .BookManualAsync(new CreateManualAppointmentRequest(branch.Id, service.Id, professional.Id, _start, foreignClient.Id, null, null)));
    }

    private (Branch Branch, Service Service, Professional Professional) Seed()
    {
        var branch = new Branch(_tenantId, "Centro");
        var service = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var professional = new Professional(branch.Id, "Ana");
        professional.SetServices([service]);
        _branches.Items.Add(branch);
        _services.Items.Add(service);
        _professionals.Items.Add(professional);
        return (branch, service, professional);
    }

    private AppointmentBookingService CreateService(IAvailabilityService availability)
    {
        return new AppointmentBookingService(
            _branches,
            _services,
            _professionals,
            _clients,
            _appointments,
            _unitOfWork,
            availability,
            new FakeCurrentTenant(_tenantId),
            new FixedTimeProvider(_now));
    }

    private sealed class FakeAvailabilityService(params DateTimeOffset[] startTimes) : IAvailabilityService
    {
        public Task<AvailabilityResponse> GetAsync(AvailabilityQuery query, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new AvailabilityResponse(query.BranchId, query.ServiceId, query.ProfessionalId, query.Date, 30, 5, startTimes));
        }

        public Task<AvailabilityResponse> GetAsync(AvailabilityQuery query, Guid? excludeAppointmentId, int? durationMinutes, int? bufferMinutes, CancellationToken cancellationToken = default)
        {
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
}
