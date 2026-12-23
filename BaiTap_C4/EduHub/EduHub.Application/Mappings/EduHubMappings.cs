using EduHub.Application.DTOs;
using EduHub.Domain.Entities;

namespace EduHub.Application.Mappings;

public static class EduHubMappings
{
    public static ClubDto ToDto(this Club c) =>
        new(c.Id, c.Name, c.Description, c.CreatedAt);

    public static EventDto ToDto(this Event e) =>
        new(e.Id, e.Name, e.Description, e.ClubId, e.Location,
            e.StartTime, e.Capacity, e.CreatedAt);

    public static RegistrationDto ToDto(this Registration r) =>
        new(r.Id, r.MemberId, r.EventId, r.Status, r.RegisteredAt);
}