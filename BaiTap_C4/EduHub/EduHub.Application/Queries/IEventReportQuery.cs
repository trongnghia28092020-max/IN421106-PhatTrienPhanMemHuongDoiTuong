namespace EduHub.Application.Queries;

public interface IEventReportQuery
{
    Task<IReadOnlyList<EventReportRow>> GetRegistrationSummaryAsync(
        int minRegistered,
        CancellationToken ct = default);
}