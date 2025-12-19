using CloudDragon.Application.Interfaces;

namespace CloudDragon.Application.Services
{
    /// <summary>
    /// Builds standard, point-buy, or rolled ability score sets.
    /// </summary>
    public class StatBuilder : IStatBuilder
    {
        public Dictionary<string, int> BuildStandardArray()
        {
            var standard = new[] { 15, 14, 13, 12, 10, 8 };
            var keys = StatKeys();
            return keys.Zip(standard, (k, v) => (k, v)).ToDictionary(k => k.k, v => v.v);
        }

        public Dictionary<string, int> BuildPointBuy(Dictionary<string, int> baseStats)
        {
            if (baseStats is null) throw new ArgumentNullException(nameof(baseStats));
            var clamped = new Dictionary<string, int>();
            foreach (var key in StatKeys())
            {
                var value = baseStats.TryGetValue(key, out var v) ? v : 8;
                clamped[key] = Math.Clamp(value, 8, 15);
            }
            return clamped;
        }

        public Dictionary<string, int> BuildRolled(IDiceRoller roller)
        {
            if (roller is null) throw new ArgumentNullException(nameof(roller));
            var result = new Dictionary<string, int>();
            foreach (var key in StatKeys())
            {
                var score = roller.Roll(4, 6, dropLowest: 1);
                result[key] = Math.Max(3, score);
            }
            return result;
        }

        private static string[] StatKeys() => new[]
        {
            "Strength", "Dexterity", "Constitution", "Intelligence", "Wisdom", "Charisma"
        };
    }
}
