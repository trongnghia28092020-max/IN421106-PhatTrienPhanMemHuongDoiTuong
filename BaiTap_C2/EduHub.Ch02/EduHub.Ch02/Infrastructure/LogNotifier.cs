namespace EduHub.Ch02.Infrastructure;

using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

/// <summary>
/// Observer ghi log khi có sự kiện mới.
/// </summary>
public class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    public LogNotifier(IAppLogger logger) =>
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public void OnEventCreated(Event ev, Club club) =>
        _logger.Info($"[LOG] Event created: '{ev.Title}' ({club.Name})");
}