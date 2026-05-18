using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Entities;

namespace ParkingGarage.Infrastructure.Data;

public class ParkingGarageDbContext : DbContext
{
    public ParkingGarageDbContext(DbContextOptions<ParkingGarageDbContext> options)
        : base(options)
    {
    }

    public DbSet<ParkingSpot> ParkingSpots => Set<ParkingSpot>();
    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ParkingSpot>(entity =>
        {
            entity.ToTable("ParkingSpots");
            entity.HasKey(e => e.SpotId);
            entity.Property(e => e.SpotId).ValueGeneratedOnAdd();
            entity.Property(e => e.Floor).IsRequired();
            entity.Property(e => e.Bay).IsRequired().HasMaxLength(10);
            entity.Property(e => e.SpotNumber).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.SpotType).HasConversion<int>();
            entity.HasIndex(e => new { e.Floor, e.Bay, e.SpotNumber }).IsUnique();
        });

        modelBuilder.Entity<Car>(entity =>
        {
            entity.ToTable("Cars");
            entity.HasKey(e => e.CarId);
            entity.Property(e => e.CarId).ValueGeneratedOnAdd();
            entity.Property(e => e.LicensePlate).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.LicensePlate).IsUnique();
            entity.Property(e => e.CheckInTimestamp).IsRequired();
            entity.HasOne(e => e.AssignedSpot)
                  .WithMany()
                  .HasForeignKey(e => e.AssignedSpotId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
    }
}