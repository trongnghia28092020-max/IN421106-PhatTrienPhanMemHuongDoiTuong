namespace EduHub.Ch02.Infrastructure;

using EduHub.Ch02.Abstractions;

public class SlackNotificationService : INotificationService
{
    public void Send(string to, string message) =>
        Console.WriteLine($"[SLACK] to {to}: {message}");
}