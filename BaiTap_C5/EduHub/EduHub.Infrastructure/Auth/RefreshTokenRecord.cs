namespace EduHub.Infrastructure.Auth;

public sealed class RefreshTokenRecord
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid FamilyId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public Guid? ReplacedById { get; set; }

    public bool IsExpired(DateTime now) => ExpiresAtUtc <= now;
    public bool IsRevoked => RevokedAtUtc.HasValue;
}
