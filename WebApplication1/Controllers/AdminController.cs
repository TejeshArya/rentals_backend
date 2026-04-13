using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db) => _db = db;

    /// <summary>Get dashboard stats for admin panel</summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalUsers = await _db.Users.CountAsync(u => u.Role != "admin");
        var totalVehicles = await _db.Vehicles.CountAsync();
        var totalBookings = await _db.Bookings.CountAsync();
        var activeBookings = await _db.Bookings.CountAsync(b => b.Status == "confirmed");
        var totalRevenue = await _db.Bookings
            .Where(b => b.Status != "cancelled")
            .SumAsync(b => b.TotalAmount);

        return Ok(new AdminStatsDto(
            totalUsers, totalVehicles,
            totalBookings, activeBookings, totalRevenue));
    }

    /// <summary>Get recent activity for the admin dashboard</summary>
    [HttpGet("recent-bookings")]
    public async Task<IActionResult> GetRecentBookings([FromQuery] int count = 10)
    {
        var bookings = await _db.Bookings
            .Include(b => b.Vehicle)
            .Include(b => b.Customer)
            .OrderByDescending(b => b.CreatedAt)
            .Take(count)
            .Select(b => new
            {
                b.Id,
                b.Status,
                b.TotalAmount,
                b.CreatedAt,
                CustomerName = b.Customer.Name,
                VehicleName = b.Vehicle.Name
            })
            .ToListAsync();

        return Ok(bookings);
    }

    /// <summary>Get revenue by month (last 6 months)</summary>
    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue()
    {
        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
        var revenue = await _db.Bookings
            .Where(b => b.CreatedAt >= sixMonthsAgo && b.Status != "cancelled")
            .GroupBy(b => new { b.CreatedAt.Year, b.CreatedAt.Month })
            .Select(g => new
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Revenue = g.Sum(b => b.TotalAmount),
                BookingCount = g.Count()
            })
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .ToListAsync();

        return Ok(revenue);
    }

    /// <summary>Get top performing vehicles</summary>
    [HttpGet("top-vehicles")]
    public async Task<IActionResult> GetTopVehicles([FromQuery] int count = 5)
    {
        var topVehicles = await _db.Bookings
            .Include(b => b.Vehicle)
            .Where(b => b.Status != "cancelled")
            .GroupBy(b => b.VehicleId)
            .Select(g => new
            {
                VehicleId = g.Key,
                VehicleName = g.First().Vehicle.Name,
                TotalBookings = g.Count(),
                TotalRevenue = g.Sum(b => b.TotalAmount)
            })
            .OrderByDescending(v => v.TotalRevenue)
            .Take(count)
            .ToListAsync();

        return Ok(topVehicles);
    }
}
