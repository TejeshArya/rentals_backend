using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db) => _db = db;

    /// <summary>Create a new booking (Customer only)</summary>
    [HttpPost]
    [Authorize(Roles = "customer")]
    public async Task<IActionResult> Create([FromBody] CreateBookingDto dto)
    {
        var customerId = GetUserId();

        // Validate vehicle
        var vehicle = await _db.Vehicles.FindAsync(dto.VehicleId);
        if (vehicle == null) return NotFound(new { message = "Vehicle not found." });
        if (!vehicle.IsAvailable) return BadRequest(new { message = "Vehicle is not available." });

        // Validate dates
        if (dto.StartDate >= dto.EndDate)
            return BadRequest(new { message = "End date must be after start date." });
        if (dto.StartDate.Date < DateTime.UtcNow.Date)
            return BadRequest(new { message = "Start date cannot be in the past." });

        // Check for conflicting bookings
        var conflict = await _db.Bookings.AnyAsync(b =>
            b.VehicleId == dto.VehicleId &&
            b.Status != "cancelled" &&
            b.StartDate < dto.EndDate &&
            b.EndDate > dto.StartDate);

        if (conflict)
            return Conflict(new { message = "Vehicle is already booked for the selected dates." });

        // Calculate amount
        var days = (dto.EndDate - dto.StartDate).Days;
        var subtotal = vehicle.PricePerDay * days;
        var insurance = dto.HasInsurance ? 500 * days : 0;
        var serviceFee = Math.Round(subtotal * 0.05m);
        var total = subtotal + insurance + serviceFee;

        var booking = new Booking
        {
            CustomerId = customerId,
            VehicleId = dto.VehicleId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            PickupTime = dto.PickupTime,
            HasInsurance = dto.HasInsurance,
            TotalAmount = total,
            Status = "confirmed"
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        // Reload with related data
        var created = await GetBookingWithDetails(booking.Id);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, MapToResponse(created!));
    }

    /// <summary>Get a specific booking by ID</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var booking = await GetBookingWithDetails(id);
        if (booking == null) return NotFound(new { message = "Booking not found." });

        var userId = GetUserId();
        var role = GetRole();
        var isOwner = booking.CustomerId == userId || booking.Vehicle.VendorId == userId;

        if (role != "admin" && !isOwner)
            return Forbid();

        return Ok(MapToResponse(booking));
    }

    /// <summary>Get all bookings for the logged-in customer</summary>
    [HttpGet("my")]
    [Authorize(Roles = "customer")]
    public async Task<IActionResult> GetMyBookings()
    {
        var customerId = GetUserId();
        var bookings = await _db.Bookings
            .Include(b => b.Vehicle).ThenInclude(v => v.Vendor)
            .Include(b => b.Customer)
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return Ok(bookings.Select(MapToResponse));
    }

    /// <summary>Get all bookings for the logged-in vendor's vehicles</summary>
    [HttpGet("vendor")]
    [Authorize(Roles = "vendor")]
    public async Task<IActionResult> GetVendorBookings()
    {
        var vendorId = GetUserId();
        var bookings = await _db.Bookings
            .Include(b => b.Vehicle).ThenInclude(v => v.Vendor)
            .Include(b => b.Customer)
            .Where(b => b.Vehicle.VendorId == vendorId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return Ok(bookings.Select(MapToResponse));
    }

    /// <summary>Get all bookings (Admin only)</summary>
    [HttpGet("admin")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> GetAllBookings([FromQuery] string? status)
    {
        var query = _db.Bookings
            .Include(b => b.Vehicle).ThenInclude(v => v.Vendor)
            .Include(b => b.Customer)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(b => b.Status == status);

        var bookings = await query
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return Ok(bookings.Select(MapToResponse));
    }

    /// <summary>Cancel a booking</summary>
    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromBody] CancelBookingDto dto)
    {
        var booking = await GetBookingWithDetails(id);
        if (booking == null) return NotFound(new { message = "Booking not found." });

        var userId = GetUserId();
        var role = GetRole();
        var isOwner = booking.CustomerId == userId || booking.Vehicle.VendorId == userId;

        if (role != "admin" && !isOwner)
            return Forbid();

        if (booking.Status == "cancelled")
            return BadRequest(new { message = "Booking is already cancelled." });

        if (booking.Status == "completed")
            return BadRequest(new { message = "Cannot cancel a completed booking." });

        booking.Status = "cancelled";
        booking.CancellationReason = dto.Reason;
        booking.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(MapToResponse(booking));
    }

    /// <summary>Update booking status (Admin or Vendor)</summary>
    [HttpPut("{id}/status")]
    [Authorize(Roles = "vendor,admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var booking = await GetBookingWithDetails(id);
        if (booking == null) return NotFound(new { message = "Booking not found." });

        var validStatuses = new[] { "pending", "confirmed", "completed", "cancelled" };
        if (!validStatuses.Contains(status))
            return BadRequest(new { message = "Invalid status value." });

        booking.Status = status;
        booking.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(MapToResponse(booking));
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private async Task<Booking?> GetBookingWithDetails(int id) =>
        await _db.Bookings
            .Include(b => b.Vehicle).ThenInclude(v => v.Vendor)
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.Id == id);

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    private string GetRole() =>
        User.FindFirst(ClaimTypes.Role)!.Value;

    private static BookingResponseDto MapToResponse(Booking b) => new(
        b.Id,
        b.VehicleId, b.Vehicle.Name, b.Vehicle.ImageUrl, b.Vehicle.Type,
        b.CustomerId, b.Customer.Name, b.Customer.Email,
        b.StartDate, b.EndDate, b.PickupTime,
        b.HasInsurance, b.TotalAmount, b.Status,
        b.CreatedAt);
}
