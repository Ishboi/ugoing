using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ugoing.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        [Required]
        public string DisplayName { get; set; } = null!;

        public string? Country { get; set; }

        public int? GroupId { get; set; }
        public Group? Group { get; set; }
        public ICollection<ReputationVote> ReputationVotesGiven { get; set; } = new List<ReputationVote>();
        public ICollection<ReputationVote> ReputationVotesReceived { get; set; } = new List<ReputationVote>();

    }
}
