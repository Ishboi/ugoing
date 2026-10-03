using System.ComponentModel.DataAnnotations;

namespace ugoing.Models
{
    public class ReputationVote
    {
        public int Id { get; set; }
        public Guid FromUserId { get; set; }
        public ApplicationUser FromUser { get; set; } = null!;
        public Guid ToUserId { get; set; }
        public ApplicationUser ToUser { get; set; } = null!;
        public ReputationTrait Trait { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
