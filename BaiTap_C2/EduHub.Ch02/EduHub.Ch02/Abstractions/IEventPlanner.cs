namespace EduHub.Ch02.Abstractions;

using EduHub.Ch02.Domain;

/// <summary>
/// Hợp đồng lập kế hoạch sự kiện.
/// </summary>
public interface IEventPlanner
{
    Event CreateEvent(Guid clubId, string title, DateTime date, int capacity, bool isOnline);
}