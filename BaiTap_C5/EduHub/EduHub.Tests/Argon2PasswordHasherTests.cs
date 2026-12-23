using EduHub.Infrastructure.Security;

namespace EduHub.Tests;

public sealed class Argon2PasswordHasherTests
{
    [Fact]
    public void Hash_UsesExpectedFormatAndSizes()
    {
        var hasher = new Argon2PasswordHasher();

        var encoded = hasher.Hash("Strong-password-123!");
        var parts = encoded.Split(':');

        Assert.Equal(2, parts.Length);
        Assert.Equal(16, Convert.FromBase64String(parts[0]).Length);
        Assert.Equal(32, Convert.FromBase64String(parts[1]).Length);
    }

    [Fact]
    public void Verify_ReturnsTrueOnlyForOriginalPassword()
    {
        var hasher = new Argon2PasswordHasher();
        var encoded = hasher.Hash("Strong-password-123!");

        Assert.True(hasher.Verify("Strong-password-123!", encoded));
        Assert.False(hasher.Verify("Wrong-password-123!", encoded));
    }

    [Fact]
    public void Verify_ReturnsFalseForMalformedHash()
    {
        var hasher = new Argon2PasswordHasher();

        Assert.False(hasher.Verify("Strong-password-123!", "not-a-hash"));
        Assert.False(hasher.Verify("Strong-password-123!", "%%%:%%%"));
    }
}
