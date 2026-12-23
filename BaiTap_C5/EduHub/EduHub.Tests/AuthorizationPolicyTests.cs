using System.Security.Claims;
using EduHub.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Tests;

public sealed class AuthorizationPolicyTests
{
    [Fact]
    public async Task AdminOnly_UnauthenticatedUser_Produces401Expectation()
    {
        var result = await AuthorizeAsync(new ClaimsPrincipal(new ClaimsIdentity()));

        Assert.False(result.Succeeded);
        Assert.Equal(401, ExpectedStatus(result, isAuthenticated: false));
    }

    [Fact]
    public async Task AdminOnly_AuthenticatedMember_Produces403Expectation()
    {
        var identity = new ClaimsIdentity(
            [new Claim("role", Roles.Member)], "Bearer", "name", "role");

        var result = await AuthorizeAsync(new ClaimsPrincipal(identity));

        Assert.False(result.Succeeded);
        Assert.Equal(403, ExpectedStatus(result, isAuthenticated: true));
    }

    [Fact]
    public async Task AdminOnly_AuthenticatedAdmin_IsAuthorized()
    {
        var identity = new ClaimsIdentity(
            [new Claim("role", Roles.Admin)], "Bearer", "name", "role");

        var result = await AuthorizeAsync(new ClaimsPrincipal(identity));

        Assert.True(result.Succeeded);
    }

    private static async Task<AuthorizationResult> AuthorizeAsync(ClaimsPrincipal principal)
    {
        using var provider = new ServiceCollection()
            .AddLogging()
            .AddAuthorization(options =>
                options.AddPolicy(Policies.AdminOnly,
                    policy => policy.RequireAuthenticatedUser().RequireRole(Roles.Admin)))
            .BuildServiceProvider();

        var authorization = provider.GetRequiredService<IAuthorizationService>();
        return await authorization.AuthorizeAsync(principal, null, Policies.AdminOnly);
    }

    private static int ExpectedStatus(AuthorizationResult result, bool isAuthenticated)
        => result.Succeeded ? 200 : isAuthenticated ? 403 : 401;
}
