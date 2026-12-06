using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.Services;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/services")]
public sealed class ServicesController(IServiceCatalogService serviceCatalog) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await serviceCatalog.ListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServiceResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await serviceCatalog.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ServiceResponse>> Create(CreateServiceRequest request, CancellationToken cancellationToken)
    {
        var response = await serviceCatalog.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ServiceResponse>> Update(Guid id, UpdateServiceRequest request, CancellationToken cancellationToken)
    {
        return Ok(await serviceCatalog.UpdateAsync(id, request, cancellationToken));
    }
}
