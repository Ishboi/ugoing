using System.ComponentModel.DataAnnotations;

namespace ugoing.ViewModels
{
    public class UserProfileViewModel
    {
        public required Guid Id { get; set; }
        public required string DisplayName { get; set; }
        public string? Country { get; set; }
        public List<ReputationTraitViewModel> ReputationTraits { get; set; } = new();

    }
}
