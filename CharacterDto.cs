namespace CloudDragon.Application.DTOs
{
    public class CharacterDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public string Race { get; set; }
        public string Class { get; set; }
        public int Level { get; set; } = 1;

        public int? Age { get; set; }
        public string Mood { get; set; }

        public string Appearance { get; set; }
        public string Personality { get; set; }
        public string Ideals { get; set; }
        public string Bonds { get; set; }
        public string Backstory { get; set; }
        public string FlavorText { get; set; }

        public string ArtworkUrl { get; set; }

        public int HP { get; set; }
        public int AC { get; set; }

        public Dictionary<string, int> Stats { get; set; } = new()
        {
            { "STR", 10 },
            { "DEX", 10 },
            { "CON", 10 },
            { "INT", 10 },
            { "WIS", 10 },
            { "CHA", 10 }
        };

        public List<string> Abilities { get; set; } = new();
        public List<string> Feats { get; set; } = new();
        public List<string> Inventory { get; set; } = new();
        public List<string> Traits { get; set; } = new();
    }
}
