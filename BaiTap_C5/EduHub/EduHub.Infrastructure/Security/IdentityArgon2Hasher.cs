using EduHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace EduHub.Infrastructure.Security;

public sealed class IdentityArgon2Hasher(Argon2PasswordHasher hasher) : IPasswordHasher<AppUser>
{
    public string HashPassword(AppUser user, string password)
        => hasher.Hash(password);

    public PasswordVerificationResult VerifyHashedPassword(
        AppUser user,
        string hashedPassword,
        string providedPassword)
        => hasher.Verify(providedPassword, hashedPassword)
            ? PasswordVerificationResult.Success
            : PasswordVerificationResult.Failed;
}
