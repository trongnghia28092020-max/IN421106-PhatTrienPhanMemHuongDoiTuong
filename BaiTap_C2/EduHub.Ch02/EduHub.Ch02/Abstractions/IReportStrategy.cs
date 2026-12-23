using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Abstractions;

using EduHub.Ch02.Domain;

/// <summary>
/// Strategy xuất báo cáo thống kê theo từng định dạng.
/// </summary>
public interface IReportStrategy
{
    string Name { get; }
    string Render(IReadOnlyList<ClubStat> stats);
}
