using PeluAR.Application.Appointments;
using PeluAR.Application.Common;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain;
using PeluAR.Domain.Entities;
using PeluAR.Domain.Enums;

namespace PeluAR.Application.Tests.Appointments;

public sealed class AppointmentQueryServiceTests
{
    private readonly InMemoryRepository<Appointment> _appointments = new(x => x.Id);
    private readonly InMemoryRepository<Client> _clients = new(x => x.Id);
    private readonly InMemoryRepository<Service> _services = new(x => x.Id);
    private readonly InMemoryRepository<Professional> _professionals = new(x => x.Id);
    private readonly InMemoryRepository<Branch> _branches = new(x => x.Id);
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly DateOnly _date = new(2026, 12, 14);

    [Fact]
    public async Task ListAsync_ReturnsOnlyBranchAndDate()
    {
        var own = CreateGraph("Centro", "Ana", "11111111");
        var foreign = CreateGraph("Otra", "Beto", "22222222", Guid.NewGuid());
        AddAppointment(own, Utc(12, 0));
        AddAppointment(own, Utc(12, 0).AddDays(1));
        AddAppointment(foreign, Utc(12, 0));

        var result = await CreateService().ListAsync(new AppointmentListQuery(own.Branch.Id, _date, null, null));

        var item = Assert.Single(result);
        Assert.Equal(own.Branch.Id, item.BranchId);
        Assert.Equal("Ana", item.ProfessionalName);
        Assert.Equal("Corte", item.ServiceName);
        Assert.Equal("confirmed", item.Status);
    }

    [Fact]
    public async Task ListAsync_FiltersByProfessionalAndStatus()
    {
        var first = CreateGraph("Centro", "Ana", "11111111");
        var secondProfessional = new Professional(first.Branch.Id, "Beto");
        secondProfessional.SetServices([first.Service]);
        _professionals.Items.Add(secondProfessional);
        var secondClient = new Client(_tenantId, "Cliente 22222222", "22222222");
        _clients.Items.Add(secondClient);
        var second = new Graph(first.Branch, first.Service, secondProfessional, secondClient);
        AddAppointment(first, Utc(12, 0));
        AddAppointment(second, Utc(13, 0), cancelled: true);

        var result = await CreateService().ListAsync(new AppointmentListQuery(first.Branch.Id, _date, second.Professional.Id, "cancelled"));

        var item = Assert.Single(result);
        Assert.Equal(second.Professional.Id, item.ProfessionalId);
        Assert.Equal("cancelled", item.Status);
    }

    [Fact]
    public async Task ListAsync_OrdersByStartAt()
    {
        var graph = CreateGraph("Centro", "Ana", "11111111");
        AddAppointment(graph, Utc(13, 0));
        AddAppointment(graph, Utc(12, 0));

        var result = await CreateService().ListAsync(new AppointmentListQuery(graph.Branch.Id, _date, null, null));

        Assert.Equal(2, result.Count);
        Assert.Equal(Utc(12, 0), result[0].StartAt);
    }

    [Fact]
    public async Task ListAsync_WithInvalidStatus_ThrowsDomainException()
    {
        var graph = CreateGraph("Centro", "Ana", "11111111");

        await Assert.ThrowsAsync<DomainException>(() =>
            CreateService().ListAsync(new AppointmentListQuery(graph.Branch.Id, _date, null, "bogus")));
    }

    [Fact]
    public async Task GetAsync_ReturnsMappedDetails()
    {
        var graph = CreateGraph("Centro", "Ana", "11111111");
        var appointment = AddAppointment(graph, Utc(12, 0));

        var result = await CreateService().GetAsync(appointment.Id);

        Assert.Equal(appointment.Id, result.Id);
        Assert.Equal("Ana", result.ProfessionalName);
        Assert.Equal("Cliente 11111111", result.ClientName);
        Assert.Equal("Corte", result.ServiceName);
        Assert.Equal("confirmed", result.Status);
    }

    [Fact]
    public async Task GetAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var foreign = CreateGraph("Otra", "Beto", "22222222", Guid.NewGuid());
        var appointment = AddAppointment(foreign, Utc(12, 0));

        await Assert.ThrowsAsync<NotFoundException>(() => CreateService().GetAsync(appointment.Id));
    }

    [Fact]
    public async Task ListByClientAsync_ReturnsHistoryOrderedDescending()
    {
        var graph = CreateGraph("Centro", "Ana", "11111111");
        AddAppointment(graph, Utc(12, 0));
        AddAppointment(graph, Utc(13, 0));

        var result = await CreateService().ListByClientAsync(graph.Client.Id);

        Assert.Equal(2, result.Count);
        Assert.Equal(Utc(13, 0), result[0].StartAt);
    }

    [Fact]
    public async Task ListByClientAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var foreign = CreateGraph("Otra", "Beto", "22222222", Guid.NewGuid());

        await Assert.ThrowsAsync<NotFoundException>(() => CreateService().ListByClientAsync(foreign.Client.Id));
    }

    private Graph CreateGraph(string branchName, string professionalName, string phone, Guid? tenantId = null)
    {
        var ownerTenantId = tenantId ?? _tenantId;
        var branch = new Branch(ownerTenantId, branchName);
        var service = new Service(branch.Id, "Corte", 30, 5, 1500m);
        var professional = new Professional(branch.Id, professionalName);
        professional.SetServices([service]);
        var client = new Client(ownerTenantId, $"Cliente {phone}", phone);

        _branches.Items.Add(branch);
        _services.Items.Add(service);
        _professionals.Items.Add(professional);
        _clients.Items.Add(client);

        return new Graph(branch, service, professional, client);
    }

    private Appointment AddAppointment(Graph graph, DateTimeOffset startAt, bool cancelled = false)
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

        if (cancelled) appointment.Cancel();
        _appointments.Items.Add(appointment);
        return appointment;
    }

    private AppointmentQueryService CreateService()
    {
        return new AppointmentQueryService(
            _appointments,
            _clients,
            _services,
            _professionals,
            _branches,
            new FakeCurrentTenant(_tenantId));
    }

    private DateTimeOffset Utc(int hour, int minute)
    {
        return new DateTimeOffset(_date.Year, _date.Month, _date.Day, hour, minute, 0, TimeSpan.Zero);
    }

    private sealed record Graph(Branch Branch, Service Service, Professional Professional, Client Client);
}
