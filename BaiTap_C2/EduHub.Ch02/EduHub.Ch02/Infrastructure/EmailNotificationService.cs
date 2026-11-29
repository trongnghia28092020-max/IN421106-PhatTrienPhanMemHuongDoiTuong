namespace EduHub.Ch02.Infrastructure;

using EduHub.Ch02.Abstractions;

public class EmailNotificationService : INotificationService
{
    public void Send(string to, string message) =>
        Console.WriteLine($"[EMAIL] to {to}: {message}");
}