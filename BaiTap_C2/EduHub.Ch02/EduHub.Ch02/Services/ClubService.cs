namespace EduHub.Ch02.Services;

using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

/// <summary>
/// Điều phối nghiệp vụ quản lý câu lạc bộ và thành viên.
/// </summary>
public class ClubService
{
    private readonly IClubRepository _clubs;
    private readonly INotificationService _notifier;
    private readonly IAppLogger _logger;

    public ClubService(IClubRepository clubs, INotificationService notifier, IAppLogger logger)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Club CreateClub(string name, string description, string contactEmail)
    {
        var club = Club.Create(name, description);
        _clubs.Add(club);
        _logger.Info($"Club created: {club.Name}");
        _notifier.Send(contactEmail, $"Club '{club.Name}' has been created.");
        return club;
    }

    public void AddMemberToClub(Guid clubId, Member member)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Không tìm thấy câu lạc bộ.");
        club.AddMember(member);
        _logger.Info($"Added member {member.Name} to {club.Name}");
    }
}