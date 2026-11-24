namespace ugoing.Models
{
    public class RideParticipant
    {
        public int RideId { get; set; }
        public Ride Ride { get; set; } = null!;
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
        public bool IsAttending { get; set; } = true;
        public bool AttendanceConfirmed { get; set; } = false;
    }
}
