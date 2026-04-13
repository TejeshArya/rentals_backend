namespace WebApplication1.Models;

public class Vehicle
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Type { get; set; } = ""; // sedan | suv | hatchback | luxury | bike
    public decimal PricePerDay { get; set; }
    public string Location { get; set; } = "";
    public string City { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public int Seats { get; set; }
    public string FuelType { get; set; } = ""; // petrol | diesel | electric | hybrid
    public string Transmission { get; set; } = ""; // manual | automatic
    public int Year { get; set; }
    public double Rating { get; set; } = 0;
    public int TotalReviews { get; set; } = 0;
    public bool IsAvailable { get; set; } = true;
    public string Description { get; set; } = "";

    // Foreign key
    public int VendorId { get; set; }
    public User Vendor { get; set; } = null!;

    // Navigation
    public ICollection<Booking> Bookings { get; set; } = [];

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
