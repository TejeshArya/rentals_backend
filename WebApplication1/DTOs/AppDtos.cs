namespace WebApplication1.DTOs;

// ─── Auth ────────────────────────────────────────────────────────────────────

public record RegisterDto(
    string Name,
    string Email,
    string Phone,
    string City,
    string Password,
    string Role // "customer" | "vendor"
);

public record LoginDto(
    string Email,
    string Password
);

public record AuthResponseDto(
    string Token,
    string Role,
    string Name,
    int UserId
);

// ─── User ────────────────────────────────────────────────────────────────────

public record UserProfileDto(
    int Id,
    string Name,
    string Email,
    string Phone,
    string City,
    string Role,
    DateTime CreatedAt
);

public record UpdateProfileDto(
    string Name,
    string Phone,
    string City
);

// ─── Vehicle ─────────────────────────────────────────────────────────────────

public record VehicleDto(
    string Name,
    string Brand,
    string Type,
    decimal PricePerDay,
    string Location,
    string City,
    string ImageUrl,
    int Seats,
    string FuelType,
    string Transmission,
    int Year,
    string Description
);

public record VehicleResponseDto(
    int Id,
    string Name,
    string Brand,
    string Type,
    decimal PricePerDay,
    string Location,
    string City,
    string ImageUrl,
    int Seats,
    string FuelType,
    string Transmission,
    int Year,
    double Rating,
    int TotalReviews,
    bool IsAvailable,
    string Description,
    int VendorId,
    string VendorName,
    DateTime CreatedAt
);

// ─── Booking ─────────────────────────────────────────────────────────────────

public record CreateBookingDto(
    int VehicleId,
    DateTime StartDate,
    DateTime EndDate,
    string PickupTime,
    bool HasInsurance
);

public record BookingResponseDto(
    int Id,
    int VehicleId,
    string VehicleName,
    string VehicleImage,
    string VehicleType,
    int CustomerId,
    string CustomerName,
    string CustomerEmail,
    DateTime StartDate,
    DateTime EndDate,
    string PickupTime,
    bool HasInsurance,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt
);

public record CancelBookingDto(string Reason);

// ─── Dashboard ───────────────────────────────────────────────────────────────

public record AdminStatsDto(
    int TotalUsers,
    int TotalVehicles,
    int TotalBookings,
    int ActiveBookings,
    decimal TotalRevenue
);
