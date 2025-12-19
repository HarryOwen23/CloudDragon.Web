namespace CloudDragon.Application.Services
{
    public static class AbilityScoreModifierService
    {
        public static int GetModifier(int score) => (int)Math.Floor((score - 10) / 2.0);

        public static string GetModifierString(int score)
        {
            var mod = GetModifier(score);
            return mod >= 0 ? $"+{mod}" : mod.ToString();
        }

        public static IEnumerable<KeyValuePair<int, int>> GetModifierTable() =>
            Enumerable.Range(1, 30).Select(s => new KeyValuePair<int, int>(s, GetModifier(s)));
    }
}
