using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.Schedules;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/schedules")]
public sealed class SchedulesController(IScheduleService scheduleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ScheduleResponse>>> List([FromQuery] Guid? branchId, [FromQuery] Guid? professionalId, CancellationToken cancellationToken)
    {
        return Ok(await scheduleService.ListAsync(branchId, professionalId, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ScheduleResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await scheduleService.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ScheduleResponse>> Create(CreateScheduleRequest request, CancellationToken cancellationToken)
    {
        var response = await scheduleService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await scheduleService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
