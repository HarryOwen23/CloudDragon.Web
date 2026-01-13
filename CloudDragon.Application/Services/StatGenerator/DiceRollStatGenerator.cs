using System.Linq;

namespace CloudDragon.Application.Services.StatGenerator
{
    /// <summary>
    /// Generates stats by rolling 4d6 drop-lowest per ability and applies race bonuses.
    /// </summary>
    public class DiceRollStatGenerator
    {
        private readonly Random _random = new();

        public Dictionary<string, int> GenerateStats(string? race)
        {
            var stats = new Dictionary<string, int>();
            foreach (var key in StatKeys())
            {
                var rolls = Enumerable.Range(0, 4).Select(_ => _random.Next(1, 7)).OrderByDescending(v => v).Take(3);
                stats[key] = rolls.Sum();
            }
            ApplyRace(stats, race);
            return stats;
        }

        private static IEnumerable<string> StatKeys() => new[]
        {
            "Strength", "Dexterity", "Constitution", "Intelligence", "Wisdom", "Charisma"
        };

        private static void ApplyRace(Dictionary<string, int> stats, string? race)
        {
            var bonuses = Application.Services.RaceModifierService.GetRace(race).AbilityScoreBonuses;
            foreach (var bonus in bonuses)
            {
                stats[bonus.Key] = stats.TryGetValue(bonus.Key, out var current) ? current + bonus.Value : bonus.Value;
            }
        }
    }
}
