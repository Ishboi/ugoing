using System.ComponentModel.DataAnnotations;

namespace ugoing.Models
{
    public enum RideDifficulty
    {
        [Display(Name = "Surprise")]
        Surprise = 0,
        [Display(Name = "7 years old")]
        SevenYearsOld = 1,
        [Display(Name = "Starting")]
        Starting = 2,
        [Display(Name = "Chill")]
        Chill = 3,
        [Display(Name = "Need a Challenge")]
        NeedAChallenge = 4,
        [Display(Name = "Tough")]
        Tough = 5,
        [Display(Name = "Masochist")]
        Masochist = 6,
        [Display(Name = "Impossible for Some")]
        ImpossibleForSome = 7

    }
}
