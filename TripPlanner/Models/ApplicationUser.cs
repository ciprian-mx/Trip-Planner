using Microsoft.AspNetCore.Identity;

namespace TripPlanner.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public virtual ICollection<Trip> OrganizedTrips { get; set; } = new List<Trip>();

    public virtual ICollection<TripParticipant> TripParticipants { get; set; } = new List<TripParticipant>();
}