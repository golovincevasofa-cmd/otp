
using Microsoft.EntityFrameworkCore;
using отп1.Models;

namespace отп1.Data;

public class DataContext : DbContext
{
    public DataContext() { }

    public DataContext(DbContextOptions<DataContext> options)
        : base(options)
    {
    }

    public DbSet<Car> Cars { get; set; } = null!;
    public DbSet<Driver> Drivers { get; set; } = null!;
    public DbSet<Fuel> Fuels { get; set; } = null!;
    public DbSet<Transportation> Transportations { get; set; } = null!;

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=otp;Username=postgres");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Car>()
            .HasMany<Driver>()
            .WithOne(d => d.Car)
            .HasForeignKey(d => d.CarId);
    
        modelBuilder.Entity<Car>()
            .HasMany<Transportation>()
            .WithOne(t => t.Car)
            .HasForeignKey(t => t.CarId);

        modelBuilder.Entity<Driver>()
            .HasMany<Transportation>()
            .WithOne(t => t.Driver)
            .HasForeignKey(t => t.DriverId);

        modelBuilder.Entity<Fuel>()
            .HasMany<Transportation>()
            .WithOne(t => t.Fuel)
            .HasForeignKey(t => t.FuelId);
    }
}
