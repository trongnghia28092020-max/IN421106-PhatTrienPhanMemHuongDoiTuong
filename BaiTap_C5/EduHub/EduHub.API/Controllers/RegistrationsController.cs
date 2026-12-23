using EduHub.API.Contracts;
using EduHub.Application.Commands;
using EduHub.Application.DTOs;
using EduHub.Application.Mappings;
using EduHub.Application.Services;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduHub.API.Controllers;

[ApiController]
[Authorize]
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
        if (!User.IsInRole(Roles.Admin))
        {
            if (!Guid.TryParse(User.FindFirstValue("sub"), out var memberId))
                return Forbid();
            list = list.Where(r => r.MemberId == memberId).ToList();
        }
        return Ok(list.Select(r => r.ToDto()).ToList());
    }

    [HttpPost("api/events/{eventId:guid}/registrations")]
    public async Task<ActionResult<RegistrationDto>> Register(
        Guid eventId,
        RegisterEventRequest request,
        CancellationToken ct = default)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var memberId))
            return Forbid();

        var dto = await handler.HandleAsync(
            new RegisterForEventCommand(memberId, eventId), ct);

        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [HttpDelete("api/events/{eventId:guid}/registrations/{registrationId:guid}")]
    public async Task<IActionResult> Cancel(
        Guid eventId,
        Guid registrationId,
        CancellationToken ct = default)
    {
        var registration = await registrations.GetByIdAsync(registrationId, ct);
        if (registration is null || registration.EventId != eventId)
            return NotFound();

        if (!User.IsInRole(Roles.Admin) &&
            (!Guid.TryParse(User.FindFirstValue("sub"), out var memberId) ||
             registration.MemberId != memberId))
            return Forbid();

        await handler.CancelAsync(registrationId, ct);
        return NoContent();
    }
}