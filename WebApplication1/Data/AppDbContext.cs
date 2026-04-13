using System;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Use the exact deterministic values that were used when the existing
        // migration was generated so the model snapshot matches the current model.
        // Changing seeded values after creating a migration causes EF to report
        // pending model changes when calling `Database.Migrate()`.
        const string adminPasswordHash = "$2a$11$jFzk7udFoPQ2y2UOzUuZN.fGLm4GdevdX6g5lzQYDlp5jGksNhK6C";
        const string vendorPasswordHash = "$2a$11$1DBWig4rPiCUaKqga0OVbu.5aLQFoZe8c07Pju/KonmFLKThq8k4a";

        // User: unique email
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // User -> Vehicles (one vendor has many vehicles)
        modelBuilder.Entity<Vehicle>()
            .HasOne(v => v.Vendor)
            .WithMany(u => u.Vehicles)
            .HasForeignKey(v => v.VendorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Booking -> Customer
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Customer)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Booking -> Vehicle
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Vehicle)
            .WithMany(v => v.Bookings)
            .HasForeignKey(b => b.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed admin user
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Name = "Admin",
            Email = "admin@agentrentals.com",
            Phone = "9999999999",
            City = "Mumbai",
            Role = "admin",
            PasswordHash = adminPasswordHash,
            IsActive = true,
            CreatedAt = new DateTime(2026, 4, 13, 15, 9, 8, 400, DateTimeKind.Utc).AddTicks(4426)
        });

        // Seed a vendor
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 2,
            Name = "Premium Rentals",
            Email = "vendor@agentrentals.com",
            Phone = "9888888888",
            City = "Mumbai",
            Role = "vendor",
            PasswordHash = vendorPasswordHash,
            IsActive = true,
            CreatedAt = new DateTime(2026, 4, 13, 15, 9, 9, 9, DateTimeKind.Utc).AddTicks(5571)
        });

        // Seed sample vehicles
            modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle
            {
                Id = 1,
                Name = "Mercedes-Benz S-Class",
                Brand = "Mercedes-Benz",
                Type = "luxury",
                PricePerDay = 2500,
                Location = "Andheri West",
                City = "Mumbai",
                ImageUrl = "https://images.unsplash.com/photo-1617469767019-1ed4e08c955c?auto=format&fit=crop&q=80&w=800",
                Seats = 5,
                FuelType = "petrol",
                Transmission = "automatic",
                Year = 2023,
                Rating = 4.8,
                TotalReviews = 124,
                IsAvailable = true,
                Description = "Experience ultimate luxury with the Mercedes-Benz S-Class. Perfect for business trips and special occasions.",
                VendorId = 2,
                CreatedAt = new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(6464)
            },
            new Vehicle
            {
                Id = 2,
                Name = "Toyota Fortuner",
                Brand = "Toyota",
                Type = "suv",
                PricePerDay = 1800,
                Location = "Bandra",
                City = "Mumbai",
                ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&q=80&w=800",
                Seats = 7,
                FuelType = "diesel",
                Transmission = "automatic",
                Year = 2023,
                Rating = 4.6,
                TotalReviews = 89,
                IsAvailable = true,
                Description = "The iconic Toyota Fortuner — powerful, spacious, and reliable for all terrains.",
                VendorId = 2,
                CreatedAt = new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(8270)
            },
            new Vehicle
            {
                Id = 3,
                Name = "Honda City",
                Brand = "Honda",
                Type = "sedan",
                PricePerDay = 900,
                Location = "Powai",
                City = "Mumbai",
                ImageUrl = "https://images.unsplash.com/photo-1590362891991-f776e747a588?auto=format&fit=crop&q=80&w=800",
                Seats = 5,
                FuelType = "petrol",
                Transmission = "manual",
                Year = 2022,
                Rating = 4.4,
                TotalReviews = 210,
                IsAvailable = true,
                Description = "Comfortable and fuel-efficient Honda City for city commutes and intercity travel.",
                VendorId = 2,
                CreatedAt = new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(8284)
            },
            new Vehicle
            {
                Id = 4,
                Name = "Tata Nexon EV",
                Brand = "Tata",
                Type = "suv",
                PricePerDay = 1200,
                Location = "Koramangala",
                City = "Bangalore",
                ImageUrl = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&q=80&w=800",
                Seats = 5,
                FuelType = "electric",
                Transmission = "automatic",
                Year = 2023,
                Rating = 4.5,
                TotalReviews = 67,
                IsAvailable = true,
                Description = "Eco-friendly Tata Nexon EV with 300km+ range. Perfect for the environmentally conscious traveler.",
                VendorId = 2,
                CreatedAt = new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(8294)
            },
            new Vehicle
            {
                Id = 5,
                Name = "Royal Enfield Classic 350",
                Brand = "Royal Enfield",
                Type = "bike",
                PricePerDay = 600,
                Location = "Connaught Place",
                City = "Delhi",
                ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&q=80&w=800",
                Seats = 2,
                FuelType = "petrol",
                Transmission = "manual",
                Year = 2022,
                Rating = 4.7,
                TotalReviews = 305,
                IsAvailable = true,
                Description = "Iconic Royal Enfield Classic 350 for the ultimate riding experience on Indian roads.",
                VendorId = 2,
                CreatedAt = new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(8305)
            }
        );
    }
}
