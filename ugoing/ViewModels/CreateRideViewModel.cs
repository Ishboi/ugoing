using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using ugoing.Models;

namespace ugoing.ViewModels
{
    public class CreateRideViewModel
    {
        [Required]
        public string Country { get; set; } = null!;
        [Required]
        public string Location { get; set; } = null!;
        public RideDifficulty Difficulty { get; set; } = RideDifficulty.Surprise;
        [Display(Name = "Activities")]
        public List<int> SelectedActivityIds { get; set; } = new();
        public List<SelectListItem> AvailableActivities { get; set; } = new();

    }
}
