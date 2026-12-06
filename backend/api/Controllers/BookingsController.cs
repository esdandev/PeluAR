using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PeluAR.Application.Appointments;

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
}
