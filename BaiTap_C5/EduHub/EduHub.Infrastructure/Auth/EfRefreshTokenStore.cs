using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Auth;

public sealed class EfRefreshTokenStore(EduHubDbContext db) : IRefreshTokenStore
{
    public Task<RefreshTokenRecord?> FindAsync(string tokenHash, CancellationToken ct = default)
        => db.RefreshTokens.SingleOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

    public async Task<IReadOnlyList<RefreshTokenRecord>> GetFamilyAsync(
        Guid familyId,
        CancellationToken ct = default)
        => await db.RefreshTokens.Where(x => x.FamilyId == familyId).ToListAsync(ct);

    public async Task AddAsync(RefreshTokenRecord record, CancellationToken ct = default)
        => await db.RefreshTokens.AddAsync(record, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);
}
