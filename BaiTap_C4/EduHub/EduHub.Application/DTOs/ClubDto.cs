namespace EduHub.Application.DTOs;

public record ClubDto(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAt);