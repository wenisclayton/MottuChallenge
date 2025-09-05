using Microsoft.EntityFrameworkCore;
using MottuChallenge.Domain.Entities;

namespace MottuChallenge.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Motorcycle> Motorcycles { get; set; }
        public DbSet<DeliveryDriver> DeliveryDrivers { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<MotorcycleNotification> MotorcycleNotifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Motorcycle
            modelBuilder.Entity<Motorcycle>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Identifier).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Model).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LicensePlate).IsRequired().HasMaxLength(10);
                entity.HasIndex(e => e.LicensePlate).IsUnique();
                entity.Property(e => e.Year).IsRequired();
                entity.Property(e => e.IsAvailable).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
            });

            // Configure DeliveryDriver
            modelBuilder.Entity<DeliveryDriver>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Identifier).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Cnpj).IsRequired().HasMaxLength(14);
                entity.HasIndex(e => e.Cnpj).IsUnique();
                entity.Property(e => e.DriverLicenseNumber).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.DriverLicenseNumber).IsUnique();
                entity.Property(e => e.DriverLicenseType).IsRequired();
                entity.Property(e => e.BirthDate).IsRequired();
                entity.Property(e => e.DriverLicenseImagePath).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
            });

            // Configure Rental
            modelBuilder.Entity<Rental>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MotorcycleId).IsRequired();
                entity.Property(e => e.DeliveryDriverId).IsRequired();
                entity.Property(e => e.StartDate).IsRequired();
                entity.Property(e => e.EndDate).IsRequired();
                entity.Property(e => e.ExpectedEndDate).IsRequired();
                entity.Property(e => e.Plan).IsRequired();
                entity.Property(e => e.DailyRate).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalCost).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();

                // Relationships
                entity.HasOne(e => e.Motorcycle)
                    .WithMany(m => m.Rentals)
                    .HasForeignKey(e => e.MotorcycleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.DeliveryDriver)
                    .WithMany(d => d.Rentals)
                    .HasForeignKey(e => e.DeliveryDriverId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure MotorcycleNotification
            modelBuilder.Entity<MotorcycleNotification>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MotorcycleId).IsRequired();
                entity.Property(e => e.MotorcycleIdentifier).IsRequired().HasMaxLength(100);
                entity.Property(e => e.MotorcycleYear).IsRequired();
                entity.Property(e => e.Message).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.IsProcessed).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
            });
        }
    }
}

