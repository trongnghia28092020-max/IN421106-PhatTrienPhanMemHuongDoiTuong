namespace EduHub.Ch02.Infrastructure;

using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

/// <summary>
/// Decorator bọc IClubRepository để ghi log trước khi gọi kho dữ liệu thật.
/// </summary>
public class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _logger.Info($"[repo] Add club '{club.Name}'");
        _inner.Add(club);
    }

    public IReadOnlyList<Club> GetAll() => _inner.GetAll();

    public Club? GetById(Guid id) => _inner.GetById(id);
}