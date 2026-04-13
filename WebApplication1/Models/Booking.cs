namespace WebApplication1.Models;

public class Booking
{
    public int Id { get; set; }

    // Customer
    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    // Vehicle
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    // Booking details
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string PickupTime { get; set; } = "10:00";
    public bool HasInsurance { get; set; } = false;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "pending"; // pending | confirmed | cancelled | completed

    public string? CancellationReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
