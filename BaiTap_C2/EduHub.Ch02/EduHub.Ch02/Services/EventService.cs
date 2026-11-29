namespace EduHub.Ch02.Services;

using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

/// <summary>
/// Điều phối nghiệp vụ tạo sự kiện (hỗ trợ Observer) và điểm danh.
/// </summary>
public class EventService : IEventPlanner, IEventCheckIn
{
    private readonly IClubReader _clubs;
    private readonly IAppLogger _logger;
    private readonly List<IEventObserver> _observers = new();
    private readonly List<Event> _events = new();
    private readonly List<Registration> _registrations = new();
    private readonly List<CheckIn> _checkIns = new();

    public EventService(IClubReader clubs, IAppLogger logger)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Subscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IEventObserver observer) => _observers.Remove(observer);

    public Event CreateEvent(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Không tìm thấy câu lạc bộ tổ chức sự kiện.");

        var ev = Event.Create(clubId, title, date, capacity, isOnline);
        _events.Add(ev);

        foreach (var observer in _observers.ToList())
        {
            observer.OnEventCreated(ev, club);
        }

        return ev;
    }

    public Registration Register(Guid eventId, Guid memberId)
    {
        var ev = _events.FirstOrDefault(e => e.Id == eventId)
            ?? throw new InvalidOperationException("Không tìm thấy sự kiện.");

        var currentCount = _registrations.Count(r => r.EventId == eventId && r.Status != RegistrationStatus.Cancelled);
        if (!ev.HasCapacity(currentCount))
            throw new InvalidOperationException("Sự kiện đã hết chỗ.");

        var reg = Registration.Create(memberId, eventId);
        _registrations.Add(reg);
        return reg;
    }

    public CheckIn CheckInMember(Guid registrationId, string method)
    {
        var reg = _registrations.FirstOrDefault(r => r.Id == registrationId)
            ?? throw new InvalidOperationException("Không tìm thấy phiếu đăng ký.");

        if (reg.Status != RegistrationStatus.Confirmed)
            throw new InvalidOperationException("Chỉ phiếu đăng ký đã xác nhận mới được check-in.");

        var checkIn = CheckIn.Create(registrationId, method);
        _checkIns.Add(checkIn);
        _logger.Info($"Check-in recorded for registration {registrationId}");
        return checkIn;
    }

    public IReadOnlyList<ClubStat> BuildStats()
    {
        return _clubs.GetAll().Select(club =>
        {
            var clubEvents = _events.Where(e => e.ClubId == club.Id).ToList();
            var eventIds = clubEvents.Select(e => e.Id).ToHashSet();
            var regs = _registrations.Where(r => eventIds.Contains(r.EventId)).ToList();
            var regIds = regs.Select(r => r.Id).ToHashSet();
            var checkInCount = _checkIns.Count(c => regIds.Contains(c.RegistrationId));

            return new ClubStat(
                club.Name,
                club.MemberCount(),
                clubEvents.Count,
                regs.Count,
                checkInCount);
        }).ToList();
    }
}