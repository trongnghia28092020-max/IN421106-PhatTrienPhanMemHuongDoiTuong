namespace EduHub.Domain.Entities;

public sealed class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTime CheckedInAt { get; private set; }

    private CheckIn() { }

    public static CheckIn CreateForRegistration(Guid registrationId, DateTime? checkedInAt = null)
    {
        if (registrationId == Guid.Empty)
            throw new ArgumentException("RegistrationId không hợp lệ.", nameof(registrationId));

        return new CheckIn
        {
            Id = Guid.NewGuid(),
            RegistrationId = registrationId,
            CheckedInAt = checkedInAt?.ToUniversalTime() ?? DateTime.UtcNow
        };
    }

    public bool Verify(Guid registrationId)
        => RegistrationId == registrationId;
}
