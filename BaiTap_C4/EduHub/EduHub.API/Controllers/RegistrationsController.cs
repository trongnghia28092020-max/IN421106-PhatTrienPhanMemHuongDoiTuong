using EduHub.API.Contracts;
using EduHub.Application.Commands;
using EduHub.Application.DTOs;
using EduHub.Application.Mappings;
using EduHub.Application.Services;
using EduHub.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
public class RegistrationsController(
    RegisterForEventCommandHandler handler,
    IRegistrationRepository registrations) : ControllerBase
{
    [HttpGet("api/events/{eventId:guid}/registrations")]
    public async Task<ActionResult<IReadOnlyList<RegistrationDto>>> GetByEvent(
        Guid eventId,
        CancellationToken ct = default)
    {
        var list = await registrations.GetByEventIdAsync(eventId, ct);
        return Ok(list.Select(r => r.ToDto()).ToList());
    }

    [HttpPost("api/events/{eventId:guid}/registrations")]
    public async Task<ActionResult<RegistrationDto>> Register(
        Guid eventId,
        RegisterEventRequest request,
        CancellationToken ct = default)
    {
        var dto = await handler.HandleAsync(
            new RegisterForEventCommand(request.MemberId, eventId), ct);

        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [HttpDelete("api/events/{eventId:guid}/registrations/{registrationId:guid}")]
    public async Task<IActionResult> Cancel(
        Guid eventId,
        Guid registrationId,
        CancellationToken ct = default)
    {
        await handler.CancelAsync(registrationId, ct);
        return NoContent();
    }
}