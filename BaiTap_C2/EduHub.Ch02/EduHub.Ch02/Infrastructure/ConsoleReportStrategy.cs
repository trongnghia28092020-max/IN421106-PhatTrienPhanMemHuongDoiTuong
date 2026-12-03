namespace EduHub.Ch02.Infrastructure;

using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

/// <summary>
/// Strategy xuất báo cáo dạng văn bản gọn trên Console.
/// </summary>
public class ConsoleReportStrategy : IReportStrategy
{
    public string Name => "Console";

    public string Render(IReadOnlyList<ClubStat> stats) =>
        string.Join(
            Environment.NewLine,
            stats.Select(s => $"Club: {s.ClubName} | Members: {s.Members} | Events: {s.Events} | Registered: {s.Registered} | CheckedIn: {s.CheckedIn}"));
}