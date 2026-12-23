using EduHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace EduHub.Infrastructure.Auth;

public sealed class RefreshCommandHandler(
    IRefreshTokenStore refreshTokens,
    UserManager<AppUser> users,
    AuthService auth)
{
    public async Task<AuthResult> HandleAsync(string rawToken, CancellationToken ct = default)
    {
        var record = await refreshTokens.FindAsync(AuthService.HashRefreshToken(rawToken), ct);
        if (record is null || record.IsExpired(DateTime.UtcNow))
            throw new UnauthorizedAccessException("Refresh token không hợp lệ hoặc đã hết hạn.");

        if (record.IsRevoked)
        {
            var family = await refreshTokens.GetFamilyAsync(record.FamilyId, ct);
            foreach (var item in family)
                item.RevokedAtUtc ??= DateTime.UtcNow;
            await refreshTokens.SaveChangesAsync(ct);
            throw new UnauthorizedAccessException("Phát hiện refresh token reuse; toàn bộ phiên đã bị thu hồi.");
        }

        var user = await users.FindByIdAsync(record.UserId.ToString());
        if (user is null)
            throw new UnauthorizedAccessException("Người dùng không tồn tại.");

        record.RevokedAtUtc = DateTime.UtcNow;
        var result = await auth.RotateAsync(user, record.FamilyId, ct);
        var replacement = await refreshTokens.FindAsync(AuthService.HashRefreshToken(result.RefreshToken), ct);
        record.ReplacedById = replacement?.Id;
        await refreshTokens.SaveChangesAsync(ct);
        return result;
    }

    public async Task RevokeAsync(string rawToken, CancellationToken ct = default)
    {
        var record = await refreshTokens.FindAsync(AuthService.HashRefreshToken(rawToken), ct);
        if (record is null || record.IsRevoked)
            return;

        record.RevokedAtUtc = DateTime.UtcNow;
        await refreshTokens.SaveChangesAsync(ct);
    }
}
