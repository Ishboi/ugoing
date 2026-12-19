using System.ComponentModel.DataAnnotations;

namespace ugoing.Models
{
    public class Ride
    {
        public int Id { get; set; }
        [Required]
        public string Country { get; set; } = null!;
        [Required]
        public string Location { get; set; } = null!;
        public RideDifficulty Difficulty { get; set; }
        
        public Guid? CreatedByUserId { get; set; }
        public ApplicationUser? CreatedByUser { get; set; }
        public ICollection<Activity> Activities { get; set; } = new List<Activity>();
        public DateTime? CompletedRideDate { get; set; } = null;
    }
}
