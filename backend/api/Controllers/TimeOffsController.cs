using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.TimeOffs;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/time-offs")]
public sealed class TimeOffsController(ITimeOffService timeOffService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TimeOffResponse>>> List(
        [FromQuery] Guid? branchId,
        [FromQuery] Guid? professionalId,
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        CancellationToken cancellationToken)
    {
        return Ok(await timeOffService.ListAsync(branchId, professionalId, from, to, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TimeOffResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await timeOffService.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<TimeOffResponse>> Create(CreateTimeOffRequest request, CancellationToken cancellationToken)
    {
        var response = await timeOffService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await timeOffService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
