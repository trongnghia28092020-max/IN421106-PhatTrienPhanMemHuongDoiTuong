namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng gửi thông báo qua một kênh cụ thể.
/// </summary>
public interface INotificationService
{
    void Send(string to, string message);
}