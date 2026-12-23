using EduHub.API.Contracts;
using EduHub.Application.Commands;
using EduHub.Application.Common.Pagination;
using EduHub.Application.DTOs;
using EduHub.Application.Queries;
using EduHub.Application.Services;
using EduHub.Infrastructure.Auth;
using EduHub.Infrastructure.CheckIns;
using EduHub.Infrastructure.Security;
using EduHub.Domain.Interfaces;
using EduHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(
    EventService service,
    IEventRepository events,
    QrTokenService qrTokens,
    CheckInService checkIns) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<EventDto>>> GetAll(
        [FromQuery] Guid? clubId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
        => Ok(await service.GetEventsAsync(
            new GetEventsQuery(clubId, search, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventDto>> GetById(Guid id, CancellationToken ct = default)
        => Ok(await service.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(
        CreateEventRequest req,
        CancellationToken ct = default)
    {
        var dto = await service.CreateAsync(
            new CreateEventCommand(
                req.Name, req.Description, req.ClubId, req.Location, req.StartTime, req.Capacity),
            ct);

        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EventDto>> Update(
        Guid id,
        CreateEventRequest req,
        CancellationToken ct = default)
        => Ok(await service.UpdateAsync(
            id,
            new CreateEventCommand(
                req.Name, req.Description, req.ClubId, req.Location, req.StartTime, req.Capacity),
            ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }

    [Authorize(Policy = Policies.CanIssueQr)]
    [HttpPost("{id:guid}/qr")]
    public async Task<ActionResult<QrTokenResponse>> GenerateQr(Guid id, CancellationToken ct = default)
    {
        if (await events.GetByIdAsync(id, ct) is null)
            return NotFound(new { error = "Sự kiện không tồn tại." });

        var expiresAt = DateTime.UtcNow.AddMinutes(15);
        return Ok(new QrTokenResponse(qrTokens.Create(id, expiresAt.AddMinutes(-15)), expiresAt));
    }

    [Authorize]
    [EnableRateLimiting("CheckInPerUser")]
    [HttpPost("{eventId:guid}/check-in")]
    public async Task<ActionResult<CheckIn>> CheckIn(
        Guid eventId,
        CheckInRequest request,
        CancellationToken ct = default)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var memberId))
            return Forbid();

        return Ok(await checkIns.CheckInAsync(eventId, memberId, request.QrToken, ct));
    }
}