using Microsoft.EntityFrameworkCore;
using VenueAutomationAPI.Models;

namespace VenueAutomationAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Venue> Venues { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Venue>(venue =>
        {
            venue.ToTable("Venues");

            venue.HasKey(v => v.Id);

            venue.Property(v => v.Name)
            .HasMaxLength(100)
            .IsRequired();

            venue.Property(v => v.Category)
            .HasMaxLength(50)
            .IsRequired();

            venue.Property(v => v.Location)
            .HasMaxLength(200)
            .IsRequired();

            venue.Property(v => v.Source)
            .HasMaxLength(100)
            .IsRequired();

            venue.Property(v => v.Description)
            .HasMaxLength(500);

            venue.Property(v => v.IsActive)
            .IsRequired();

            venue.Property(v => v.RetrievedAt)
            .IsRequired();
        });
    }
}
