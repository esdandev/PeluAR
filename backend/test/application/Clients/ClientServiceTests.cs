using PeluAR.Application.Appointments;
using PeluAR.Application.Clients;
using PeluAR.Application.Common;
using PeluAR.Application.Tests.Common;
using PeluAR.Domain.Entities;

namespace PeluAR.Application.Tests.Clients;

public sealed class ClientServiceTests
{
    private readonly InMemoryRepository<Client> _clients = new(x => x.Id);
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeAppointmentQueryService _appointmentQuery = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    [Fact]
    public async Task SearchAsync_ByPartialName_IsCaseInsensitive()
    {
        _clients.Items.Add(new Client(_tenantId, "Juan Perez", "11111111"));
        _clients.Items.Add(new Client(_tenantId, "Ana Gomez", "22222222"));

        var result = await CreateService().SearchAsync(new ClientListQuery("juan"));

        var item = Assert.Single(result);
        Assert.Equal("Juan Perez", item.FullName);
    }

    [Fact]
    public async Task SearchAsync_ByPhoneDigits()
    {
        _clients.Items.Add(new Client(_tenantId, "Juan Perez", "+54 9 11 1234-5678"));
        _clients.Items.Add(new Client(_tenantId, "Ana Gomez", "22222222"));

        var result = await CreateService().SearchAsync(new ClientListQuery("1234"));

        var item = Assert.Single(result);
        Assert.Equal("5491112345678", item.Phone);
    }

    [Fact]
    public async Task SearchAsync_OnlyCurrentTenant()
    {
        _clients.Items.Add(new Client(_tenantId, "Juan Perez", "11111111"));
        _clients.Items.Add(new Client(Guid.NewGuid(), "Ajeno", "22222222"));

        var result = await CreateService().SearchAsync(new ClientListQuery(null));

        var item = Assert.Single(result);
        Assert.Equal("Juan Perez", item.FullName);
    }

    [Fact]
    public async Task GetAsync_IncludesHistory()
    {
        var client = new Client(_tenantId, "Juan Perez", "11111111", "  Nota interna  ");
        _clients.Items.Add(client);
        _appointmentQuery.History = [CreateAppointmentResponse(client.Id)];

        var result = await CreateService().GetAsync(client.Id);

        Assert.Equal("Nota interna", result.Notes);
        Assert.Single(result.History);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesDetailsAndSaves()
    {
        var client = new Client(_tenantId, "Juan Perez", "11111111");
        _clients.Items.Add(client);

        var result = await CreateService().UpdateAsync(client.Id, new UpdateClientRequest("  Juan Gomez  ", "(011) 1234.5678", "  Vip  "));

        Assert.Equal("Juan Gomez", result.FullName);
        Assert.Equal("01112345678", result.Phone);
        Assert.Equal("Vip", result.Notes);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_WithPhoneOfAnotherClient_ThrowsConflict()
    {
        var client = new Client(_tenantId, "Juan Perez", "11111111");
        _clients.Items.Add(client);
        _clients.Items.Add(new Client(_tenantId, "Ana Gomez", "22222222"));

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateService().UpdateAsync(client.Id, new UpdateClientRequest("Juan Perez", "22222222", null)));
    }

    [Fact]
    public async Task UpdateAsync_FromAnotherTenant_ThrowsNotFound()
    {
        var foreign = new Client(Guid.NewGuid(), "Ajeno", "11111111");
        _clients.Items.Add(foreign);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService().UpdateAsync(foreign.Id, new UpdateClientRequest("Ajeno", "11111111", null)));
    }

    private ClientService CreateService()
    {
        return new ClientService(_clients, _unitOfWork, _appointmentQuery, new FakeCurrentTenant(_tenantId));
    }

    private static AppointmentResponse CreateAppointmentResponse(Guid clientId)
    {
        return new AppointmentResponse(
            Guid.NewGuid(),
            Guid.NewGuid(),
            clientId,
            "Juan Perez",
            "11111111",
            Guid.NewGuid(),
            "Corte",
            Guid.NewGuid(),
            "Ana",
            new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 12, 14, 12, 30, 0, TimeSpan.Zero),
            30,
            5,
            1500m,
            "attended");
    }

    private sealed class FakeAppointmentQueryService : IAppointmentQueryService
    {
        public IReadOnlyList<AppointmentResponse> History { get; set; } = [];

        public Task<IReadOnlyList<AppointmentResponse>> ListAsync(AppointmentListQuery query, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<AppointmentResponse>>([]);
        }

        public Task<IReadOnlyList<AppointmentResponse>> ListByClientAsync(Guid clientId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(History);
        }

        public Task<AppointmentSummaryResponse> GetSummaryAsync(Guid branchId, DateOnly date, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<AppointmentResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}
