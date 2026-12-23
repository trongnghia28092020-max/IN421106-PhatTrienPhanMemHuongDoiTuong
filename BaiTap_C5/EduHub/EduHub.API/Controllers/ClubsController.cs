using EduHub.Application.Common.Exceptions;
using EduHub.Application.Common.Pagination;
using EduHub.Application.DTOs;
using EduHub.Application.Mappings;
using EduHub.API.Contracts;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/clubs")]
[Authorize]
public class ClubsController(
    IClubRepository clubs,
    IUnitOfWork uow) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ClubDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var req = PageRequest.Of(page, pageSize);
        var (items, total) = await clubs.SearchAsync(search, req.Skip, req.PageSize, ct);
        return Ok(new PagedResult<ClubDto>(
            items.Select(c => c.ToDto()).ToList(), total, req.Page, req.PageSize));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClubDto>> GetById(Guid id, CancellationToken ct = default)
    {
        var club = await clubs.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Câu lạc bộ không tồn tại.");
        return Ok(club.ToDto());
    }

    [HttpPost]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<ActionResult<ClubDto>> Create(
        CreateClubRequest request,
        CancellationToken ct = default)
    {
        var club = Club.Create(request.Name, request.Description);
        clubs.Add(club);
        await uow.SaveChangesAsync(ct);

        var dto = club.ToDto();
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<ActionResult<ClubDto>> Update(
        Guid id,
        CreateClubRequest request,
        CancellationToken ct = default)
    {
        var club = await clubs.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Câu lạc bộ không tồn tại.");

        club.Update(request.Name, request.Description);
        await uow.SaveChangesAsync(ct);
        return Ok(club.ToDto());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
    {
        var club = await clubs.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Câu lạc bộ không tồn tại.");

        clubs.Remove(club);
        await uow.SaveChangesAsync(ct);
        return NoContent();
    }
}