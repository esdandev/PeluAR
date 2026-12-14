using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.Professionals;
using PeluAR.Application.Schedules;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/professionals")]
public sealed class ProfessionalsController(IProfessionalCatalogService professionalCatalog, IScheduleService schedules) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProfessionalResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await professionalCatalog.ListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProfessionalResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await professionalCatalog.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ProfessionalResponse>> Create(CreateProfessionalRequest request, CancellationToken cancellationToken)
    {
        var response = await professionalCatalog.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}/schedules")]
    public async Task<ActionResult<IReadOnlyList<ScheduleResponse>>> ReplaceSchedules(Guid id, ReplaceProfessionalSchedulesRequest request, CancellationToken cancellationToken)
    {
        return Ok(await schedules.ReplaceProfessionalAsync(id, request, cancellationToken));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProfessionalResponse>> Update(Guid id, UpdateProfessionalRequest request, CancellationToken cancellationToken)
    {
        return Ok(await professionalCatalog.UpdateAsync(id, request, cancellationToken));
    }
}
