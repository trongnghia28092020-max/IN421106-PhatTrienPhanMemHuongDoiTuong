using System.Data;
using Dapper;
using EduHub.Application.Queries;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Queries;

public class DapperEventReportQuery(EduHubDbContext db) : IEventReportQuery
{
    private const string Sql = """
        SELECT e."Name" AS "EventName",
               c."Name" AS "ClubName",
               e."Capacity" AS "Capacity",
               COUNT(r."Id")::int AS "Registered"
        FROM events e
        JOIN clubs c ON c."Id" = e."ClubId"
        LEFT JOIN registrations r
          ON r."EventId" = e."Id" AND r."Status" <> 'Cancelled'
        GROUP BY e."Id", e."Name", c."Name", e."Capacity"
        HAVING COUNT(r."Id") >= @minRegistered
        ORDER BY "Registered" DESC, "EventName"
        """;

    public async Task<IReadOnlyList<EventReportRow>> GetRegistrationSummaryAsync(
        int minRegistered,
        CancellationToken ct = default)
    {
        IDbConnection conn = db.Database.GetDbConnection();
        var rawRows = await conn.QueryAsync<ReportRaw>(
            new CommandDefinition(Sql, new { minRegistered }, cancellationToken: ct));

        var result = rawRows
            .Select(x => new EventReportRow(
                x.EventName,
                x.ClubName,
                x.Capacity,
                x.Registered,
                x.Capacity == 0 ? 0 : Math.Round((double)x.Registered / x.Capacity * 100, 2)))
            .ToList();

        return result;
    }

    private sealed record ReportRaw(
        string EventName,
        string ClubName,
        int Capacity,
        int Registered);
}