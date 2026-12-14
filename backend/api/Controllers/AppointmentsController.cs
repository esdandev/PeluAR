using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.Appointments;
using PeluAR.Application.Availability;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/appointments")]
public sealed class AppointmentsController(IAppointmentBookingService bookingService, IAppointmentQueryService queryService, IAppointmentLifecycleService lifecycleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AppointmentResponse>>> List([FromQuery] AppointmentListQuery query, CancellationToken cancellationToken)
    {
        return Ok(await queryService.ListAsync(query, cancellationToken));
    }

    [HttpGet("summary")]
    public async Task<ActionResult<AppointmentSummaryResponse>> Summary([FromQuery] Guid branchId, [FromQuery] DateOnly date, CancellationToken cancellationToken)
    {
        return Ok(await queryService.GetSummaryAsync(branchId, date, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AppointmentResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await queryService.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType<AppointmentResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<AppointmentResponse>> Create(CreateManualAppointmentRequest request, CancellationToken cancellationToken)
    {
        var response = await bookingService.BookManualAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("{id:guid}/attended")]
    public async Task<ActionResult<AppointmentResponse>> MarkAttended(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await lifecycleService.MarkAttendedByAdminAsync(id, cancellationToken));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<AppointmentResponse>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await lifecycleService.CancelByAdminAsync(id, cancellationToken));
    }

    [HttpPost("{id:guid}/reschedule")]
    public async Task<ActionResult<AppointmentResponse>> Reschedule(Guid id, AdminRescheduleAppointmentRequest request, CancellationToken cancellationToken)
    {
        return Ok(await lifecycleService.RescheduleByAdminAsync(id, request, cancellationToken));
    }

    [HttpGet("{id:guid}/availability")]
    public async Task<ActionResult<AvailabilityResponse>> GetRescheduleAvailability(Guid id, [FromQuery] DateOnly date, [FromQuery] Guid? professionalId, CancellationToken cancellationToken)
    {
        return Ok(await lifecycleService.GetRescheduleAvailabilityAsync(id, date, professionalId, cancellationToken));
    }
}
