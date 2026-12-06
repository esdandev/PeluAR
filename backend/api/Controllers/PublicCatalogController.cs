using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.PublicCatalog;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/public")]
public sealed class PublicCatalogController(IPublicCatalogService catalogService) : ControllerBase
{
    [HttpGet("catalog")]
    [AllowAnonymous]
    public async Task<ActionResult<PublicCatalogResponse>> Get(CancellationToken cancellationToken)
    {
        return Ok(await catalogService.GetAsync(cancellationToken));
    }
}
