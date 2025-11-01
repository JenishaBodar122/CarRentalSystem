using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Models;

namespace CarRentalSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Car)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial admin user (password: admin123)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Admin",
                    Email = "admin@carrental.com",
                    PasswordHash = "$2a$11$DX3.hUskPqvAn1j1gRF2UOfGOmrCmW06RKfftUVtDpZ4IaeSvL9Xu", // admin123
                    Phone = "1234567890",
                    Address = "Admin Office",
                    Role = "Admin",
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Seed sample cars
            var baseDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            modelBuilder.Entity<Car>().HasData(
                new Car
                {
                    Id = 1,
                    Brand = "Toyota",
                    Model = "Camry",
                    PricePerDay = 45.00m,
                    ImageUrl = "/images/cars/camry.jpg",
                    Availability = true,
                    Type = "Sedan",
                    Year = "2023",
                    Description = "Comfortable and reliable sedan for daily commute",
                    CreatedAt = baseDate
                },
                new Car
                {
                    Id = 2,
                    Brand = "Honda",
                    Model = "CR-V",
                    PricePerDay = 55.00m,
                    ImageUrl = "/images/cars/crv.jpg",
                    Availability = true,
                    Type = "SUV",
                    Year = "2023",
                    Description = "Spacious SUV perfect for family trips",
                    CreatedAt = baseDate
                },
                new Car
                {
                    Id = 3,
                    Brand = "BMW",
                    Model = "X5",
                    PricePerDay = 95.00m,
                    ImageUrl = "/images/cars/bmwx5.jpg",
                    Availability = true,
                    Type = "SUV",
                    Year = "2024",
                    Description = "Luxury SUV with premium features",
                    CreatedAt = baseDate
                },
                new Car
                {
                    Id = 4,
                    Brand = "Tesla",
                    Model = "Model 3",
                    PricePerDay = 85.00m,
                    ImageUrl = "/images/cars/tesla3.jpg",
                    Availability = true,
                    Type = "Sedan",
                    Year = "2024",
                    Description = "Electric car with autopilot features",
                    CreatedAt = baseDate
                },
                new Car
                {
                    Id = 5,
                    Brand = "Ford",
                    Model = "Mustang",
                    PricePerDay = 75.00m,
                    ImageUrl = "/images/cars/mustang.jpg",
                    Availability = true,
                    Type = "Sports",
                    Year = "2023",
                    Description = "Iconic sports car for thrilling drives",
                    CreatedAt = baseDate
                },
                new Car
                {
                    Id = 6,
                    Brand = "Chevrolet",
                    Model = "Tahoe",
                    PricePerDay = 65.00m,
                    ImageUrl = "/images/cars/tahoe.jpg",
                    Availability = true,
                    Type = "SUV",
                    Year = "2023",
                    Description = "Large SUV with spacious interior",
                    CreatedAt = baseDate
                }
            );
        }
    }
}
