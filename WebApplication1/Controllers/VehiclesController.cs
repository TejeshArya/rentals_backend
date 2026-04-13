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
public class VehiclesController : ControllerBase
{
    private readonly AppDbContext _db;

    public VehiclesController(AppDbContext db) => _db = db;

    /// <summary>Get all available vehicles with optional filters</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? city,
        [FromQuery] string? type,
        [FromQuery] string? fuelType,
        [FromQuery] string? transmission,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? search)
    {
        var query = _db.Vehicles
            .Include(v => v.Vendor)
            .Where(v => v.IsAvailable)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(v => v.City.ToLower() == city.ToLower());

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(v => v.Type.ToLower() == type.ToLower());

        if (!string.IsNullOrWhiteSpace(fuelType))
            query = query.Where(v => v.FuelType.ToLower() == fuelType.ToLower());

        if (!string.IsNullOrWhiteSpace(transmission))
            query = query.Where(v => v.Transmission.ToLower() == transmission.ToLower());

        if (minPrice.HasValue)
            query = query.Where(v => v.PricePerDay >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(v => v.PricePerDay <= maxPrice.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(v =>
                v.Name.ToLower().Contains(search.ToLower()) ||
                v.Brand.ToLower().Contains(search.ToLower()) ||
                v.City.ToLower().Contains(search.ToLower()));

        var vehicles = await query
            .OrderByDescending(v => v.Rating)
            .Select(v => MapToResponse(v))
            .ToListAsync();

        return Ok(vehicles);
    }

    /// <summary>Get a single vehicle by ID</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var vehicle = await _db.Vehicles
            .Include(v => v.Vendor)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null) return NotFound(new { message = "Vehicle not found." });

        return Ok(MapToResponse(vehicle));
    }

    /// <summary>Get vehicles owned by the logged-in vendor</summary>
    [HttpGet("my")]
    [Authorize(Roles = "vendor")]
    public async Task<IActionResult> GetMyVehicles()
    {
        var vendorId = GetUserId();
        var vehicles = await _db.Vehicles
            .Include(v => v.Vendor)
            .Where(v => v.VendorId == vendorId)
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => MapToResponse(v))
            .ToListAsync();

        return Ok(vehicles);
    }

    /// <summary>Add a new vehicle (Vendor only)</summary>
    [HttpPost]
    [Authorize(Roles = "vendor,admin")]
    public async Task<IActionResult> Create([FromBody] VehicleDto dto)
    {
        var vendorId = GetUserId();

        var vehicle = new Vehicle
        {
            Name = dto.Name,
            Brand = dto.Brand,
            Type = dto.Type,
            PricePerDay = dto.PricePerDay,
            Location = dto.Location,
            City = dto.City,
            ImageUrl = dto.ImageUrl,
            Seats = dto.Seats,
            FuelType = dto.FuelType,
            Transmission = dto.Transmission,
            Year = dto.Year,
            Description = dto.Description,
            VendorId = vendorId
        };

        _db.Vehicles.Add(vehicle);
        await _db.SaveChangesAsync();

        // Reload with vendor info
        await _db.Entry(vehicle).Reference(v => v.Vendor).LoadAsync();
        return CreatedAtAction(nameof(Get), new { id = vehicle.Id }, MapToResponse(vehicle));
    }

    /// <summary>Update a vehicle (Vendor who owns it or Admin)</summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "vendor,admin")]
    public async Task<IActionResult> Update(int id, [FromBody] VehicleDto dto)
    {
        var vehicle = await _db.Vehicles.Include(v => v.Vendor).FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle == null) return NotFound(new { message = "Vehicle not found." });

        var userId = GetUserId();
        var role = GetRole();
        if (role != "admin" && vehicle.VendorId != userId)
            return Forbid();

        vehicle.Name = dto.Name;
        vehicle.Brand = dto.Brand;
        vehicle.Type = dto.Type;
        vehicle.PricePerDay = dto.PricePerDay;
        vehicle.Location = dto.Location;
        vehicle.City = dto.City;
        vehicle.ImageUrl = dto.ImageUrl;
        vehicle.Seats = dto.Seats;
        vehicle.FuelType = dto.FuelType;
        vehicle.Transmission = dto.Transmission;
        vehicle.Year = dto.Year;
        vehicle.Description = dto.Description;

        await _db.SaveChangesAsync();
        return Ok(MapToResponse(vehicle));
    }

    /// <summary>Toggle vehicle availability</summary>
    [HttpPatch("{id}/availability")]
    [Authorize(Roles = "vendor,admin")]
    public async Task<IActionResult> ToggleAvailability(int id)
    {
        var vehicle = await _db.Vehicles.FindAsync(id);
        if (vehicle == null) return NotFound(new { message = "Vehicle not found." });

        var userId = GetUserId();
        var role = GetRole();
        if (role != "admin" && vehicle.VendorId != userId)
            return Forbid();

        vehicle.IsAvailable = !vehicle.IsAvailable;
        await _db.SaveChangesAsync();
        return Ok(new { isAvailable = vehicle.IsAvailable });
    }

    /// <summary>Delete a vehicle</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "vendor,admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await _db.Vehicles.FindAsync(id);
        if (vehicle == null) return NotFound(new { message = "Vehicle not found." });

        var userId = GetUserId();
        var role = GetRole();
        if (role != "admin" && vehicle.VendorId != userId)
            return Forbid();

        _db.Vehicles.Remove(vehicle);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Vehicle deleted successfully." });
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    private string GetRole() =>
        User.FindFirst(ClaimTypes.Role)!.Value;

    private static VehicleResponseDto MapToResponse(Vehicle v) => new(
        v.Id, v.Name, v.Brand, v.Type, v.PricePerDay,
        v.Location, v.City, v.ImageUrl, v.Seats, v.FuelType,
        v.Transmission, v.Year, v.Rating, v.TotalReviews,
        v.IsAvailable, v.Description,
        v.VendorId, v.Vendor?.Name ?? "", v.CreatedAt);
}
