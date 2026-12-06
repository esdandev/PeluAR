using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.Clients;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/clients")]
public sealed class ClientsController(IClientService clientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientSummary>>> Search([FromQuery] ClientListQuery query, CancellationToken cancellationToken)
    {
        return Ok(await clientService.SearchAsync(query, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClientDetailResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await clientService.GetAsync(id, cancellationToken));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ClientDetailResponse>> Update(Guid id, UpdateClientRequest request, CancellationToken cancellationToken)
    {
        return Ok(await clientService.UpdateAsync(id, request, cancellationToken));
    }
}
