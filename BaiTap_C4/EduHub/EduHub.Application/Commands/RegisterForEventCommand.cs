namespace EduHub.Application.Commands;

public record RegisterForEventCommand(Guid MemberId, Guid EventId);