namespace CloudDragon.Application.Services.StatGenerator
{
    /// <summary>
    /// Generates stats using the standard array and applies race bonuses.
    /// </summary>
    public class StandardArrayStatGenerator
    {
        public Dictionary<string, int> GenerateStats(Dictionary<string, int> preferences, string? race)
        {
            // Standard array 15, 14, 13, 12, 10, 8 assigned in provided order
            var standard = new Queue<int>(new[] { 15, 14, 13, 12, 10, 8 });
            var stats = new Dictionary<string, int>();

            if (preferences is null) preferences = new Dictionary<string, int>();

            foreach (var key in preferences.Keys)
            {
                stats[key] = standard.Count > 0 ? standard.Dequeue() : 8;
            }

            ApplyRace(stats, race);
            return stats;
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
