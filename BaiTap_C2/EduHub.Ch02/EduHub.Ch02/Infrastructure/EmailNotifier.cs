namespace EduHub.Ch02.Infrastructure;

using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

/// <summary>
/// Observer gửi thông báo qua INotificationService khi có sự kiện mới.
/// </summary>
public class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notifier;

    public EmailNotifier(INotificationService notifier) =>
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));

    public void OnEventCreated(Event ev, Club club)
    {
        foreach (var member in club.Members)
        {
            _notifier.Send(member.Email, $"New event '{ev.Title}' in {club.Name}");
        }
    }
}