namespace EduHub.Application.DTOs;

public record RegistrationDto(
    Guid Id,
    Guid MemberId,
    Guid EventId,
    string Status,
    DateTime RegisteredAt);