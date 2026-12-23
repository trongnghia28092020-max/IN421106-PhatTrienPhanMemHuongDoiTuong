using EduHub.API.Contracts;
using EduHub.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("AuthPerIp")]
public sealed class AuthController(
    AuthService auth,
    RefreshCommandHandler refresh) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        try
        {
            var result = await auth.RegisterAsync(request.Email, request.Password, request.DisplayName, ct);
            return StatusCode(StatusCodes.Status201Created, ToResponse(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await auth.LoginAsync(request.Email, request.Password, ct);
        return result is null
            ? Unauthorized(new { error = "Email hoặc mật khẩu không đúng." })
            : Ok(ToResponse(result));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(ToResponse(await refresh.HandleAsync(request.RefreshToken, ct)));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request, CancellationToken ct)
    {
        await refresh.RevokeAsync(request.RefreshToken, ct);
        return NoContent();
    }

    private static AuthResponse ToResponse(AuthResult result)
        => new(result.AccessToken, result.RefreshToken, result.ExpiresIn,
            result.UserId, result.DisplayName, result.Roles);
}
