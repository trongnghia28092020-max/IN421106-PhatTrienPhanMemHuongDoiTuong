using EduHub.Infrastructure.Auth;
using EduHub.Infrastructure.Identity;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Tests;

public sealed class RefreshTokenRotationTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly ServiceProvider provider;

    public RefreshTokenRotationTests()
    {
        connection = new SqliteConnection("Filename=:memory:");
        connection.Open();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)),
                ["Jwt:AccessTokenMinutes"] = "15",
                ["Jwt:RefreshTokenDays"] = "7"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddDbContext<EduHubDbContext>(options => options.UseSqlite(connection));
        services.AddIdentityCore<AppUser>(options => options.User.RequireUniqueEmail = true)
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<EduHubDbContext>();
        services.AddScoped<Argon2PasswordHasher>();
        services.AddScoped<IPasswordHasher<AppUser>, IdentityArgon2Hasher>();
        services.AddScoped<IRefreshTokenStore, EfRefreshTokenStore>();
        services.AddScoped<AuthService>();
        services.AddScoped<RefreshCommandHandler>();
        provider = services.BuildServiceProvider();
        provider.GetRequiredService<EduHubDbContext>().Database.EnsureCreated();
    }

    [Fact]
    public async Task Refresh_RotatesToken_AndOldTokenCannotBeUsedAgain()
    {
        using var scope = provider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
        await roleManager.CreateAsync(new AppRole { Name = Roles.Member });

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = "member@example.test",
            Email = "member@example.test",
            DisplayName = "Test Member"
        };
        Assert.True((await userManager.CreateAsync(user, "Strong-password-123!")).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(user, Roles.Member)).Succeeded);

        var auth = scope.ServiceProvider.GetRequiredService<AuthService>();
        var handler = scope.ServiceProvider.GetRequiredService<RefreshCommandHandler>();
        var first = await auth.LoginAsync(user.Email, "Strong-password-123!");
        Assert.NotNull(first);

        var rotated = await handler.HandleAsync(first.RefreshToken);
        Assert.NotEqual(first.RefreshToken, rotated.RefreshToken);

        var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(first.RefreshToken));
        Assert.Contains("reuse", ex.Message, StringComparison.OrdinalIgnoreCase);

        var store = scope.ServiceProvider.GetRequiredService<IRefreshTokenStore>();
        var family = await store.GetFamilyAsync(
            (await store.FindAsync(AuthService.HashRefreshToken(rotated.RefreshToken)))!.FamilyId);
        Assert.All(family, token => Assert.True(token.IsRevoked));
    }

    public void Dispose()
    {
        provider.Dispose();
        connection.Dispose();
    }
}
