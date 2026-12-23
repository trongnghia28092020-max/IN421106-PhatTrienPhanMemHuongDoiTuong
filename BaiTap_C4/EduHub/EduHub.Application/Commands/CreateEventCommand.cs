namespace EduHub.Application.Commands;

public record CreateEventCommand(
    string Name,
    string Description,
    Guid ClubId,
    string Location,
    DateTime StartTime,
    int Capacity);