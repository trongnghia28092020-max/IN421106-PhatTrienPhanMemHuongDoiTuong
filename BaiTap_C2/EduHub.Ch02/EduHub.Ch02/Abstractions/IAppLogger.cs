namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng ghi log ứng dụng.
/// </summary>
public interface IAppLogger
{
    void Info(string message);
    void Warn(string message);
}