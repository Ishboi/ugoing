using ugoing.Models;

namespace ugoing.Extensions
{
    public static class ReputationTraitExtensions
    {
        public static string GetDisplayName(this ReputationTrait trait)
        {
            var traitLabel = trait switch
            {
                ReputationTrait.Shady => "Shady 🌚",
                ReputationTrait.Chill => "Chill 😎",
                ReputationTrait.Toxic => "Toxic ☣️",
                ReputationTrait.Friendly => "Friendly 🤝",
                ReputationTrait.Nice => "Nice 💚",
                ReputationTrait.Openminded => "Open minded ☮️",
                ReputationTrait.Boomer => "Boomer 👴",
                ReputationTrait.HasBeefWith => "Has Beef With 🥩",
                ReputationTrait.Bot => "Bot 🤖",
                ReputationTrait.Zombie => "Zombie 🧟",
                _ => "❓"
            };
            return traitLabel;
        }
    }
}
