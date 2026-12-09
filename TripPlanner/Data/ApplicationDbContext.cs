using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Models;

namespace TripPlanner.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Trip> Trips { get; set; }
    public DbSet<TripParticipant> TripParticipants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TripParticipant>()
            .HasKey(tp => new { tp.TripId, tp.UserId });

        modelBuilder.Entity<TripParticipant>()
            .HasOne(tp => tp.Trip)
            .WithMany(t => t.TripParticipants)
            .HasForeignKey(tp => tp.TripId);

        modelBuilder.Entity<TripParticipant>()
            .HasOne(tp => tp.User)
            .WithMany(u => u.TripParticipants)
            .HasForeignKey(tp => tp.UserId);

        modelBuilder.Entity<Trip>()
            .HasOne(t => t.Organizer)
            .WithMany(u => u.OrganizedTrips)
            .HasForeignKey(t => t.OrganizerId);
    }

}