namespace WebApplication1.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string City { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "customer"; // customer | vendor | admin
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Booking> Bookings { get; set; } = [];
    public ICollection<Vehicle> Vehicles { get; set; } = [];
}
