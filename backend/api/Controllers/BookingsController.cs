using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PeluAR.Application.Appointments;
using PeluAR.Application.Availability;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController(IAppointmentBookingService bookingService, IAppointmentLifecycleService lifecycleService) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting("booking")]
    [ProducesResponseType<AppointmentResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<AppointmentResponse>> Create(CreateOnlineAppointmentRequest request, CancellationToken cancellationToken)
    {
        var response = await bookingService.BookOnlineAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("{id:guid}/cancel")]
    [AllowAnonymous]
    [EnableRateLimiting("booking")]
    public async Task<ActionResult<AppointmentResponse>> Cancel(Guid id, ClientCancelAppointmentRequest request, CancellationToken cancellationToken)
    {
        return Ok(await lifecycleService.CancelByClientAsync(id, request, cancellationToken));
    }

    [HttpPost("{id:guid}/reschedule")]
    [AllowAnonymous]
    [EnableRateLimiting("booking")]
    public async Task<ActionResult<AppointmentResponse>> Reschedule(Guid id, ClientRescheduleAppointmentRequest request, CancellationToken cancellationToken)
    {
        return Ok(await lifecycleService.RescheduleByClientAsync(id, request, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [EnableRateLimiting("booking")]
    public async Task<ActionResult<AppointmentResponse>> Get(Guid id, [FromQuery] string phone, CancellationToken cancellationToken)
    {
        return Ok(await lifecycleService.GetByClientAsync(id, phone, cancellationToken));
    }

    [HttpGet("{id:guid}/availability")]
    [AllowAnonymous]
    [EnableRateLimiting("booking")]
    public async Task<ActionResult<AvailabilityResponse>> GetAvailability(
        Guid id,
        [FromQuery] string phone,
        [FromQuery] DateOnly date,
        [FromQuery] Guid? professionalId,
        CancellationToken cancellationToken)
    {
        return Ok(await lifecycleService.GetClientRescheduleAvailabilityAsync(id, phone, date, professionalId, cancellationToken));
    }
}
