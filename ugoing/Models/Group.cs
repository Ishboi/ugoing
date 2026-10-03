using System.ComponentModel.DataAnnotations;

namespace ugoing.Models
{
    public class Group
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public string? Activity { get; set; }
        public ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();
    }
}
