using System.ComponentModel.DataAnnotations;
using ugoing.Models;

namespace ugoing.ViewModels
{
    public class RideDetailsViewModel
    {
        public required Ride Ride { get; set; }
        public bool IsAttending { get; set; }
        public List<RideParticipant> Participants { get; set; } = new();
        public bool IsCreator { get; set; } = false;
        public DateTime? CompletedRideDate { get; set; }
    }
}
