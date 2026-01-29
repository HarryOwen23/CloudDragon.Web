using System.Linq;
using CloudDragon.Application.Constants;

namespace CloudDragon.Application.Services.StatGenerator
{
    /// <summary>
    /// Generates stats using a point-buy style input and applies race bonuses.
    /// </summary>
    public class PointBuyStatGenerator
    {
        private static readonly string[] StatKeys = AbilityScoreKeys.Ordered.ToArray();

        public Dictionary<string, int> GenerateStats(Dictionary<string, int> proposed, string? race)
        {
            var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            proposed ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var key in StatKeys)
            {
                var value = proposed.TryGetValue(key, out var v) ? v : 8;
                result[key] = Math.Clamp(value, 8, 15);
            }
            ApplyRace(result, race);
            return result;
        }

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
