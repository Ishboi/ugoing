using System.ComponentModel.DataAnnotations;

namespace ugoing.ViewModels
{
    public class CreateActivityViewModel
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
    }
}
