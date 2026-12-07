
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuaiTrack.Api.Data;
using QuaiTrack.Api.DTOs;
using QuaiTrack.Api.Models;
using System.Security.Claims;




// ─────────────────────────────────────────────────────────────────────────────
// USERS CONTROLLER — solo Admin
// Pegar en Controllers.cs
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db = db;

    // GET /api/users
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _db.AppUsers
            .OrderBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .Select(u => new UserDto(
                u.Id, u.UserName, u.FullName, u.Role.ToString(),
                u.PreferredLanguage ?? "fr", u.IsActive, u.CreatedAt))
            .ToListAsync();
        return Ok(users);
    }

    // POST /api/users
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest req)
    {

        var role = User.FindFirstValue(ClaimTypes.Role);
    if (role != "Admin")
        return Forbid();

        if (await _db.AppUsers.AnyAsync(u => u.UserName == req.UserName))
            return Conflict(new { message = $"Username '{req.UserName}' already exists" });

        var user = new AppUser
        {
            UserName         = req.UserName.Trim().ToLower(),
            FullName         = req.FullName.Trim(),
            PasswordHash     = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role             = Enum.Parse<UserRole>(req.Role, true),
            PreferredLanguage = req.Language ?? "fr",
            IsActive         = true,
            CreatedAt        = DateTime.UtcNow,
        };

        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new UserDto(user.Id, user.UserName, user.FullName,
            user.Role.ToString(), user.PreferredLanguage!, user.IsActive, user.CreatedAt));
    }

    // PUT /api/users/5
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserRequest req)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(req.FullName))
            user.FullName = req.FullName.Trim();

        if (!string.IsNullOrWhiteSpace(req.Role))
            user.Role = Enum.Parse<UserRole>(req.Role, true);

        if (!string.IsNullOrWhiteSpace(req.Language))
            user.PreferredLanguage = req.Language;

        if (req.IsActive.HasValue)
            user.IsActive = req.IsActive.Value;

        if (!string.IsNullOrWhiteSpace(req.Password))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);

        await _db.SaveChangesAsync();

        return Ok(new UserDto(user.Id, user.UserName, user.FullName,
            user.Role.ToString(), user.PreferredLanguage!, user.IsActive, user.CreatedAt));
    }

    // DELETE /api/users/5  (soft delete — solo desactiva)
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user is null) return NotFound();
        user.IsActive = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// DTOs — agregar en Dtos.cs
// ─────────────────────────────────────────────────────────────────────────────

public record UserDto(
    int      Id,
    string   UserName,
    string   FullName,
    string   Role,
    string   Language,
    bool     IsActive,
    DateTime CreatedAt);

public record CreateUserRequest(
    string  UserName,
    string  FullName,
    string  Password,
    string  Role,
    string? Language);

public record UpdateUserRequest(
    string?  FullName,
    string?  Role,
    string?  Language,
    bool?    IsActive,
    string?  Password);