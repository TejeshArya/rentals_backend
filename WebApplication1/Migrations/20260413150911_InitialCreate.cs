using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Brand = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    PricePerDay = table.Column<decimal>(type: "TEXT", nullable: false),
                    Location = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    Seats = table.Column<int>(type: "INTEGER", nullable: false),
                    FuelType = table.Column<string>(type: "TEXT", nullable: false),
                    Transmission = table.Column<string>(type: "TEXT", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    Rating = table.Column<double>(type: "REAL", nullable: false),
                    TotalReviews = table.Column<int>(type: "INTEGER", nullable: false),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    VendorId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_Users_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    VehicleId = table.Column<int>(type: "INTEGER", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PickupTime = table.Column<string>(type: "TEXT", nullable: false),
                    HasInsurance = table.Column<bool>(type: "INTEGER", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    CancellationReason = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "City", "CreatedAt", "Email", "IsActive", "Name", "PasswordHash", "Phone", "Role" },
                values: new object[,]
                {
                    { 1, "Mumbai", new DateTime(2026, 4, 13, 15, 9, 8, 400, DateTimeKind.Utc).AddTicks(4426), "admin@agentrentals.com", true, "Admin", "$2a$11$jFzk7udFoPQ2y2UOzUuZN.fGLm4GdevdX6g5lzQYDlp5jGksNhK6C", "9999999999", "admin" },
                    { 2, "Mumbai", new DateTime(2026, 4, 13, 15, 9, 9, 9, DateTimeKind.Utc).AddTicks(5571), "vendor@agentrentals.com", true, "Premium Rentals", "$2a$11$1DBWig4rPiCUaKqga0OVbu.5aLQFoZe8c07Pju/KonmFLKThq8k4a", "9888888888", "vendor" }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Brand", "City", "CreatedAt", "Description", "FuelType", "ImageUrl", "IsAvailable", "Location", "Name", "PricePerDay", "Rating", "Seats", "TotalReviews", "Transmission", "Type", "VendorId", "Year" },
                values: new object[,]
                {
                    { 1, "Mercedes-Benz", "Mumbai", new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(6464), "Experience ultimate luxury with the Mercedes-Benz S-Class. Perfect for business trips and special occasions.", "petrol", "https://images.unsplash.com/photo-1617469767019-1ed4e08c955c?auto=format&fit=crop&q=80&w=800", true, "Andheri West", "Mercedes-Benz S-Class", 2500m, 4.7999999999999998, 5, 124, "automatic", "luxury", 2, 2023 },
                    { 2, "Toyota", "Mumbai", new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(8270), "The iconic Toyota Fortuner — powerful, spacious, and reliable for all terrains.", "diesel", "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&q=80&w=800", true, "Bandra", "Toyota Fortuner", 1800m, 4.5999999999999996, 7, 89, "automatic", "suv", 2, 2023 },
                    { 3, "Honda", "Mumbai", new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(8284), "Comfortable and fuel-efficient Honda City for city commutes and intercity travel.", "petrol", "https://images.unsplash.com/photo-1590362891991-f776e747a588?auto=format&fit=crop&q=80&w=800", true, "Powai", "Honda City", 900m, 4.4000000000000004, 5, 210, "manual", "sedan", 2, 2022 },
                    { 4, "Tata", "Bangalore", new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(8294), "Eco-friendly Tata Nexon EV with 300km+ range. Perfect for the environmentally conscious traveler.", "electric", "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&q=80&w=800", true, "Koramangala", "Tata Nexon EV", 1200m, 4.5, 5, 67, "automatic", "suv", 2, 2023 },
                    { 5, "Royal Enfield", "Delhi", new DateTime(2026, 4, 13, 15, 9, 9, 12, DateTimeKind.Utc).AddTicks(8305), "Iconic Royal Enfield Classic 350 for the ultimate riding experience on Indian roads.", "petrol", "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&q=80&w=800", true, "Connaught Place", "Royal Enfield Classic 350", 600m, 4.7000000000000002, 2, 305, "manual", "bike", 2, 2022 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerId",
                table: "Bookings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_VehicleId",
                table: "Bookings",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_VendorId",
                table: "Vehicles",
                column: "VendorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
