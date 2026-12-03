namespace EduHub.Ch02.Domain;

/// <summary>
/// Dữ liệu thống kê tổng hợp của một câu lạc bộ phục vụ xuất báo cáo.
/// </summary>
public record ClubStat(
    string ClubName,
    int Members,
    int Events,
    int Registered,
    int CheckedIn);
