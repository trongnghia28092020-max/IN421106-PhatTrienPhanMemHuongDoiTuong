namespace EduHub.Ch02.Services;

using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

/// <summary>
/// Dịch vụ sinh báo cáo sử dụng IReportStrategy.
/// </summary>
public class ReportService
{
    public string Generate(IReportStrategy strategy, IReadOnlyList<ClubStat> stats)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        ArgumentNullException.ThrowIfNull(stats);
        return strategy.Render(stats);
    }
}