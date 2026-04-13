using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    /// <summary>Get the logged-in user's profile</summary>
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { message = "User not found." });

        return Ok(new UserProfileDto(
            user.Id, user.Name, user.Email,
            user.Phone, user.City, user.Role, user.CreatedAt));
    }

    /// <summary>Update the logged-in user's profile</summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var userId = GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { message = "User not found." });

        user.Name = dto.Name;
        user.Phone = dto.Phone;
        user.City = dto.City;

        await _db.SaveChangesAsync();

        return Ok(new UserProfileDto(
            user.Id, user.Name, user.Email,
            user.Phone, user.City, user.Role, user.CreatedAt));
    }

    /// <summary>Change password</summary>
    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            return BadRequest(new { message = "Current password is incorrect." });

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Password changed successfully." });
    }

    // ── Admin only ─────────────────────────────────────────────────────────────

    /// <summary>Get all users (Admin only)</summary>
    [HttpGet]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> GetAll([FromQuery] string? role)
    {
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.Role == role);

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserProfileDto(
                u.Id, u.Name, u.Email, u.Phone, u.City, u.Role, u.CreatedAt))
            .ToListAsync();

        return Ok(users);
    }

    /// <summary>Deactivate or reactivate a user (Admin only)</summary>
    [HttpPatch("{id}/toggle-active")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { message = "User not found." });

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();

        return Ok(new { isActive = user.IsActive, message = user.IsActive ? "User activated." : "User deactivated." });
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}

public record ChangePasswordDto(string CurrentPassword, string NewPassword);
