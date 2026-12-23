namespace EduHub.Domain.Entities;

public class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid EventId { get; private set; }
    public string Status { get; private set; } = "Confirmed";
    public DateTime RegisteredAt { get; private set; }

    private Registration() { }

    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("MemberId không hợp lệ.", nameof(memberId));
        if (eventId == Guid.Empty)
            throw new ArgumentException("EventId không hợp lệ.", nameof(eventId));

        return new Registration
        {
            Id = Guid.NewGuid(),
            MemberId = memberId,
            EventId = eventId,
            Status = "Confirmed",
            RegisteredAt = DateTime.UtcNow
        };
    }

    public void Cancel()
    {
        Status = "Cancelled";
    }
}