using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.Availability;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/public/holidays")]
public sealed class HolidaysController(IHolidayProvider holidays) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("{year:int}")]
    public async Task<ActionResult<IReadOnlyList<Holiday>>> List(int year, CancellationToken cancellationToken)
    {
        if (year is < 2000 or > 2100) return BadRequest(new ProblemDetails { Status = 400, Title = "Año inválido", Detail = "El año debe estar entre 2000 y 2100." });
        return Ok(await holidays.GetAsync(year, cancellationToken));
    }
}
