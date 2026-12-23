using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EduHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EduHub.Infrastructure.Auth;

public sealed class AuthService(
    UserManager<AppUser> users,
    RoleManager<AppRole> roles,
    IRefreshTokenStore refreshTokens,
    IConfiguration configuration)
{
    public async Task<AuthResult> RegisterAsync(
        string email,
        string password,
        string displayName,
        CancellationToken ct = default)
    {
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email.Trim().ToLowerInvariant(),
            Email = email.Trim().ToLowerInvariant(),
            DisplayName = displayName.Trim()
        };

        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));

        var memberRole = await roles.FindByNameAsync(Roles.Member);
        if (memberRole is null)
            throw new InvalidOperationException($"Role '{Roles.Member}' chưa được cấu hình.");

        await users.AddToRoleAsync(user, Roles.Member);
        return await CreateTokensAsync(user, null, ct);
    }

    public async Task<AuthResult?> LoginAsync(
        string email,
        string password,
        CancellationToken ct = default)
    {
        var user = await users.FindByEmailAsync(email.Trim());
        if (user is null || !await users.CheckPasswordAsync(user, password))
            return null;

        return await CreateTokensAsync(user, null, ct);
    }

    internal async Task<AuthResult> RotateAsync(
        AppUser user,
        Guid familyId,
        CancellationToken ct = default)
        => await CreateTokensAsync(user, familyId, ct);

    private async Task<AuthResult> CreateTokensAsync(
        AppUser user,
        Guid? familyId,
        CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var accessMinutes = configuration.GetValue("Jwt:AccessTokenMinutes", 15);
        var refreshDays = configuration.GetValue("Jwt:RefreshTokenDays", 7);
        var key = GetSigningKey();
        var rolesForUser = await users.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? user.Id.ToString()),
            new("display_name", user.DisplayName)
        };
        claims.AddRange(rolesForUser.Select(role => new Claim("role", role)));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(accessMinutes),
            signingCredentials: credentials);

        var rawRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var record = new RefreshTokenRecord
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            FamilyId = familyId ?? Guid.NewGuid(),
            TokenHash = HashRefreshToken(rawRefreshToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(refreshDays)
        };
        await refreshTokens.AddAsync(record, ct);
        await refreshTokens.SaveChangesAsync(ct);

        return new AuthResult(
            new JwtSecurityTokenHandler().WriteToken(token),
            rawRefreshToken,
            accessMinutes * 60,
            user.Id,
            user.DisplayName,
            rolesForUser.ToArray());
    }

    public static string HashRefreshToken(string token)
        => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    internal SecurityKey GetSigningKey()
    {
        var key = configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("Jwt:Key phải được cung cấp qua secret configuration và dài tối thiểu 32 bytes.");
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    }
}

public sealed record AuthResult(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    Guid UserId,
    string DisplayName,
    IReadOnlyList<string> Roles);
