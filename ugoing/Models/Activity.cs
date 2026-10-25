using System.ComponentModel.DataAnnotations;

namespace ugoing.Models
{
    public class Activity
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        public ICollection<Ride> Rides { get; set; } = new List<Ride>();
    }
}
