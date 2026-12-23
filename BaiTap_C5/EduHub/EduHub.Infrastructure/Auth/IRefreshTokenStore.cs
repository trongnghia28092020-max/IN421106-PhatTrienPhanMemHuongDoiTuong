namespace EduHub.Infrastructure.Auth;

public interface IRefreshTokenStore
{
    Task<RefreshTokenRecord?> FindAsync(string tokenHash, CancellationToken ct = default);
    Task<IReadOnlyList<RefreshTokenRecord>> GetFamilyAsync(Guid familyId, CancellationToken ct = default);
    Task AddAsync(RefreshTokenRecord record, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
