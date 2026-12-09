namespace TripPlanner.Models;

public class TripParticipant
{
    public int TripId { get; set; }
    public string UserId { get; set; } = string.Empty;

    public virtual Trip? Trip { get; set; }
    public virtual ApplicationUser? User { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.Now;
}