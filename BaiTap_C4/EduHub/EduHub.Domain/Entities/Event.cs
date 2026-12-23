namespace EduHub.Domain.Entities;

public class Event
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Guid ClubId { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public DateTime StartTime { get; private set; }
    public int Capacity { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Event() { }

    public static Event Create(
        string name,
        Guid clubId,
        DateTime startTime,
        int capacity = 100,
        string description = "",
        string location = "Online")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên sự kiện không được để trống.", nameof(name));
        if (clubId == Guid.Empty)
            throw new ArgumentException("ClubId không hợp lệ.", nameof(clubId));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Sức chứa phải lớn hơn 0.");

        return new Event
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            ClubId = clubId,
            Location = string.IsNullOrWhiteSpace(location) ? "Online" : location.Trim(),
            StartTime = startTime.ToUniversalTime(),
            Capacity = capacity,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string name,
        string description,
        string location,
        DateTime startTime,
        int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên sự kiện không được để trống.", nameof(name));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Sức chứa phải lớn hơn 0.");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Location = string.IsNullOrWhiteSpace(location) ? "Online" : location.Trim();
        StartTime = startTime.ToUniversalTime();
        Capacity = capacity;
    }

    public bool IsFull(int activeRegistrationCount) => activeRegistrationCount >= Capacity;
}