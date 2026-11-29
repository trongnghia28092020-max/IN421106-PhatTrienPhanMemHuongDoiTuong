namespace EduHub.Ch02.Infrastructure;

using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

/// <summary>
/// Strategy xuất báo cáo dạng CSV.
/// </summary>
public class CsvReportStrategy : IReportStrategy
{
    public string Name => "CSV";

    public string Render(IReadOnlyList<ClubStat> stats)
    {
        const string header = "Club,Members,Events,Registered,CheckedIn";
        var rows = stats.Select(s => $"\"{s.ClubName}\",{s.Members},{s.Events},{s.Registered},{s.CheckedIn}");
        return header + Environment.NewLine + string.Join(Environment.NewLine, rows);
    }
}