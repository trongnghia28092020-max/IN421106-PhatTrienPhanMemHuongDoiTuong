using EduHub.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(IEventReportQuery reportQuery) : ControllerBase
{
    [HttpGet("events")]
    public async Task<ActionResult<IReadOnlyList<EventReportRow>>> GetEventsReport(
        [FromQuery] int minRegistered = 0,
        CancellationToken ct = default)
        => Ok(await reportQuery.GetRegistrationSummaryAsync(minRegistered, ct));
}