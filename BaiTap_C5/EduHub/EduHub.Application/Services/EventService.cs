using EduHub.Application.Commands;
using EduHub.Application.Common.Exceptions;
using EduHub.Application.Common.Pagination;
using EduHub.Application.DTOs;
using EduHub.Application.Mappings;
using EduHub.Application.Queries;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace EduHub.Application.Services;

public class EventService(
    IEventRepository events,
    IClubRepository clubs,
    IRegistrationRepository registrations,
    IUnitOfWork uow,
    ILogger<EventService> logger)
{
    public async Task<PagedResult<EventDto>> GetEventsAsync(
        GetEventsQuery query,
        CancellationToken ct = default)
    {
        var pageReq = PageRequest.Of(query.Page, query.PageSize);
        var (items, total) = await events.SearchAsync(
            query.ClubId, query.Search, pageReq.Skip, pageReq.PageSize, ct);

        var dtos = items.Select(e => e.ToDto()).ToList();
        return new PagedResult<EventDto>(dtos, total, pageReq.Page, pageReq.PageSize);
    }

    public async Task<EventDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var ev = await events.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Sự kiện không tồn tại.");
        return ev.ToDto();
    }

    public async Task<EventDto> CreateAsync(CreateEventCommand cmd, CancellationToken ct = default)
    {
        if (!await clubs.ExistsAsync(cmd.ClubId, ct))
            throw new BusinessRuleException("Câu lạc bộ không tồn tại.");

        var ev = Event.Create(
            cmd.Name,
            cmd.ClubId,
            cmd.StartTime.ToUniversalTime(),
            cmd.Capacity,
            cmd.Description,
            cmd.Location);

        events.Add(ev);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation(
            "Đã tạo sự kiện {EventId} cho câu lạc bộ {ClubId}",
            ev.Id, ev.ClubId);

        return ev.ToDto();
    }

    public async Task<EventDto> UpdateAsync(
        Guid id,
        CreateEventCommand cmd,
        CancellationToken ct = default)
    {
        var ev = await events.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Sự kiện không tồn tại.");

        var registered = await registrations.CountActiveByEventIdAsync(id, ct);
        if (cmd.Capacity < registered)
            throw new BusinessRuleException("Sức chứa nhỏ hơn số người đã đăng ký.");

        ev.Update(
            cmd.Name,
            cmd.Description,
            cmd.Location,
            cmd.StartTime.ToUniversalTime(),
            cmd.Capacity);

        await uow.SaveChangesAsync(ct);
        return ev.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var ev = await events.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Sự kiện không tồn tại.");

        events.Remove(ev);
        await uow.SaveChangesAsync(ct);
    }
}