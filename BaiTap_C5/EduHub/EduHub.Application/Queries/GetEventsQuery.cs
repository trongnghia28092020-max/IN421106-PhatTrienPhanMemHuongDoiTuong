namespace EduHub.Application.Queries;

public record GetEventsQuery(
    Guid? ClubId,
    string? Search,
    int Page = 1,
    int PageSize = 10);