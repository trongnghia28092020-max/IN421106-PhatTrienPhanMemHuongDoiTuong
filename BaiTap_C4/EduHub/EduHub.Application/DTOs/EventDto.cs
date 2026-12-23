namespace EduHub.Application.DTOs;

public record EventDto(
    Guid Id,
    string Name,
    string Description,
    Guid ClubId,
    string Location,
    DateTime StartTime,
    int Capacity,
    DateTime CreatedAt);