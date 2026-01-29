namespace CloudDragon.Application.Services
{
    public static class RaceModifierService
    {
        private static readonly Dictionary<string, RaceInfo> Races = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Human"] = new RaceInfo(Bonuses(new Dictionary<string, int>
            {
                ["Strength"] = 1, ["Dexterity"] = 1, ["Constitution"] = 1,
                ["Intelligence"] = 1, ["Wisdom"] = 1, ["Charisma"] = 1
            })),
            ["Elf"] = new RaceInfo(Bonuses(new Dictionary<string, int> { ["Dexterity"] = 2, ["Wisdom"] = 1 })),
            ["Dwarf"] = new RaceInfo(Bonuses(new Dictionary<string, int> { ["Constitution"] = 2, ["Strength"] = 1 })),
            ["Halfling"] = new RaceInfo(Bonuses(new Dictionary<string, int> { ["Dexterity"] = 2, ["Charisma"] = 1 })),
            ["Tiefling"] = new RaceInfo(Bonuses(new Dictionary<string, int> { ["Charisma"] = 2, ["Intelligence"] = 1 })),
            ["Dragonborn"] = new RaceInfo(Bonuses(new Dictionary<string, int> { ["Strength"] = 2, ["Charisma"] = 1 })),
        };

        public static IEnumerable<string> GetAllRaceNames() => Races.Keys.OrderBy(k => k);

        public static RaceInfo GetRace(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return RaceInfo.Empty;
            return Races.TryGetValue(name, out var race) ? race : RaceInfo.Empty;
        }

        public record RaceInfo(Dictionary<string, int> AbilityScoreBonuses)
        {
            public static RaceInfo Empty { get; } = new(Bonuses(new Dictionary<string, int>()));
        }

        private static Dictionary<string, int> Bonuses(Dictionary<string, int> bonuses) =>
            new(bonuses, StringComparer.OrdinalIgnoreCase);
    }
}
