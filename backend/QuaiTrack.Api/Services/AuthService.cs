using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuaiTrack.Api.Data;
using QuaiTrack.Api.Models;

namespace QuaiTrack.Api.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<(AppUser? user, string? accessToken, string? refreshToken)> LoginAsync(string userName, string password)
    {
        var user = await _db.AppUsers
            .FirstOrDefaultAsync(u => u.UserName == userName && u.IsActive);

        if (user == null) return (null, null, null);

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return (null, null, null);

        var accessToken  = GenerateToken(user);
        var refreshToken = await GenerateRefreshTokenAsync(user.Id);

        return (user, accessToken, refreshToken);
    }

    public async Task<(string? accessToken, string? refreshToken)> RefreshAsync(string refreshToken)
    {
        var stored = await _db.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == refreshToken);

        if (stored == null || stored.IsRevoked || stored.ExpiresAt < DateTime.UtcNow)
            return (null, null);

        // Revocar el token usado (rotación)
        stored.IsRevoked = true;

        // Generar nuevos tokens
        var newAccessToken  = GenerateToken(stored.User);
        var newRefreshToken = await GenerateRefreshTokenAsync(stored.User.Id);

        await _db.SaveChangesAsync();

        return (newAccessToken, newRefreshToken);
    }

    public async Task RevokeAsync(string refreshToken)
    {
        var stored = await _db.RefreshTokens
            .FirstOrDefaultAsync(r => r.Token == refreshToken);

        if (stored != null)
        {
            stored.IsRevoked = true;
            await _db.SaveChangesAsync();
        }
    }

  public async Task SeedPasswordsAsync()
{
    var users = await _db.AppUsers.ToListAsync();
    foreach (var user in users)
    {
        user.PasswordHash = user.UserName switch
        {
            "coord"  => BCrypt.Net.BCrypt.HashPassword("demo123"),
            "driver" => BCrypt.Net.BCrypt.HashPassword("demo123"),
            "admin"  => BCrypt.Net.BCrypt.HashPassword("demo123"),
            _        => user.PasswordHash
        };
    }
    await _db.SaveChangesAsync();
}

    private async Task<string> GenerateRefreshTokenAsync(int userId)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        _db.RefreshTokens.Add(new RefreshToken
        {
            Token     = token,
            UserId    = userId,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            IsRevoked = false
        });

        await _db.SaveChangesAsync();
        return token;
    }

    private string GenerateToken(AppUser user)
    {
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name,           user.UserName),
            new Claim(ClaimTypes.GivenName,      user.FullName),
            new Claim(ClaimTypes.Role,           user.Role.ToString()),
            new Claim("language",                user.PreferredLanguage ?? "fr"),
        };

        var token = new JwtSecurityToken(
            issuer:            _config["Jwt:Issuer"],
            audience:          _config["Jwt:Audience"],
            claims:            claims,
            expires:           DateTime.UtcNow.AddHours(double.Parse(_config["Jwt:ExpiresInHours"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}