using Microsoft.AspNetCore.Mvc;
using QuaiTrack.Api.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.ComponentModel.DataAnnotations;

namespace QuaiTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var (user, token, refreshToken) = await _auth.LoginAsync(req.UserName, req.Password);

        if (user == null || token == null)
            return Unauthorized(new { message = "Identifiants incorrects" });

        return Ok(new
        {
            token,
            refreshToken,
            user = new
            {
                id = user.Id,
                userName = user.UserName,
                fullName = user.FullName,
                role = user.Role.ToString(),
                language = user.PreferredLanguage
            }
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest req)
    {
        var (accessToken, refreshToken) = await _auth.RefreshAsync(req.RefreshToken);

        if (accessToken == null)
            return Unauthorized(new { message = "Token expiré ou invalide" });

        return Ok(new { token = accessToken, refreshToken });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest req)
    {
        await _auth.RevokeAsync(req.RefreshToken);
        return NoContent();
    }
}

public record LoginRequest(
    [Required][StringLength(50, MinimumLength = 2)] string UserName,
    [Required][StringLength(100, MinimumLength = 4)] string Password
);

public record RefreshRequest(
    [Required] string RefreshToken
);