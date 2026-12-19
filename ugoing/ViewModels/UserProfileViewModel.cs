using System.ComponentModel.DataAnnotations;
using ugoing.Models;

namespace ugoing.ViewModels
{
    public class UserProfileViewModel
    {
        public required Guid Id { get; set; }
        public required string DisplayName { get; set; }
        public string? Country { get; set; }
        public List<ReputationTraitViewModel> ReputationTraits { get; set; } = new();
        public bool CanVote { get; set; } = false;
        public List<ReputationTrait> TraitsGivenByCurrentUser { get; set; } = new();
    }
}
