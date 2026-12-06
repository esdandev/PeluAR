using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.Availability;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/availability")]
public sealed class AvailabilityController(IAvailabilityService availabilityService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<AvailabilityResponse>> Get([FromQuery] AvailabilityQuery query, CancellationToken cancellationToken)
    {
        return Ok(await availabilityService.GetAsync(query, cancellationToken));
    }
}
