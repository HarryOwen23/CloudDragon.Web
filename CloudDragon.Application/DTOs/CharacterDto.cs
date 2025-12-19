namespace CloudDragon.Application.DTOs
{
    public class CharacterDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Race { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public string? Subclass { get; set; }
        public string? Background { get; set; }
        public string? Alignment { get; set; }
        public string? Gender { get; set; }
        public int Level { get; set; } = 1;
        public int? Age { get; set; }
        public string? Mood { get; set; }
        public string? Appearance { get; set; }
        public string? Personality { get; set; }
        public string? Ideals { get; set; }
        public string? Bonds { get; set; }
        public string? Flaws { get; set; }
        public string? Backstory { get; set; }
        public string? FlavorText { get; set; }
        public string? ArtworkUrl { get; set; }
        public string? UserId { get; set; }

        public int HP { get; set; }
        public int AC { get; set; }
        public int Speed { get; set; } = 30;
        public int InitiativeBonus { get; set; }

        public Dictionary<string, int> Stats { get; set; } = new()
        {
            { "Strength", 10 },
            { "Dexterity", 10 },
            { "Constitution", 10 },
            { "Intelligence", 10 },
            { "Wisdom", 10 },
            { "Charisma", 10 }
        };

        public List<string> Abilities { get; set; } = new();
        public List<string> Feats { get; set; } = new();
        public List<string> Languages { get; set; } = new();
        public List<string> Equipment { get; set; } = new();
        public List<string> Proficiencies { get; set; } = new();
        public List<string> Inventory { get; set; } = new();
        public List<string> Traits { get; set; } = new();
        public List<string> Features { get; set; } = new();
        public List<string> SavingThrows { get; set; } = new();
        public List<string> Notes { get; set; } = new();
        public List<string> Spells { get; set; } = new();
        public List<CantripDto> Cantrips { get; set; } = new();
        public List<WeaponDto> Weapons { get; set; } = new();
        public Dictionary<string, int> Modifiers { get; set; } = new();

        public CharacterDto Clone() => (CharacterDto)MemberwiseClone();
    }
}
