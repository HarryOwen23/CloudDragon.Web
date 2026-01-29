using System.Collections.Generic;

namespace CloudDragon.Application.Constants
{
    /// <summary>
    /// Canonical ability score keys used throughout the app and tests.
    /// </summary>
    public static class AbilityScoreKeys
    {
        public static IReadOnlyList<string> Ordered { get; } = new[]
        {
            "Strength",
            "Dexterity",
            "Constitution",
            "Intelligence",
            "Wisdom",
            "Charisma"
        };

        public static IReadOnlyCollection<string> All => Ordered;
    }
}
