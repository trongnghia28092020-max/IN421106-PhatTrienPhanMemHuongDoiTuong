using EduHub.API.Contracts;
using EduHub.Application.Commands;
using EduHub.Application.Common.Pagination;
using EduHub.Application.DTOs;
using EduHub.Application.Queries;
using EduHub.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(EventService service) : ControllerBase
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
}