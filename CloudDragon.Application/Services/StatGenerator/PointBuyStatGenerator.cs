namespace CloudDragon.Application.Services.StatGenerator
{
    /// <summary>
    /// Generates stats using a point-buy style input and applies race bonuses.
    /// </summary>
    public class PointBuyStatGenerator
    {
        public Dictionary<string, int> GenerateStats(Dictionary<string, int> proposed, string? race)
        {
            proposed ??= new Dictionary<string, int>();
            var result = new Dictionary<string, int>();
            foreach (var kvp in proposed)
            {
                result[kvp.Key] = Math.Clamp(kvp.Value, 8, 15);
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
