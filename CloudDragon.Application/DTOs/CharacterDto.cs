using System.Linq;
using CloudDragon.Application.Constants;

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

        public Dictionary<string, int> Stats { get; set; } = AbilityScoreKeys.Ordered
            .ToDictionary(k => k, _ => 10, StringComparer.OrdinalIgnoreCase);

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
        public Dictionary<string, int> Modifiers { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public CharacterDto Clone()
        {
            var clone = (CharacterDto)MemberwiseClone();

            clone.Stats = new Dictionary<string, int>(Stats ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase);
            clone.Abilities = new List<string>(Abilities ?? Enumerable.Empty<string>());
            clone.Feats = new List<string>(Feats ?? Enumerable.Empty<string>());
            clone.Languages = new List<string>(Languages ?? Enumerable.Empty<string>());
            clone.Equipment = new List<string>(Equipment ?? Enumerable.Empty<string>());
            clone.Proficiencies = new List<string>(Proficiencies ?? Enumerable.Empty<string>());
            clone.Inventory = new List<string>(Inventory ?? Enumerable.Empty<string>());
            clone.Traits = new List<string>(Traits ?? Enumerable.Empty<string>());
            clone.Features = new List<string>(Features ?? Enumerable.Empty<string>());
            clone.SavingThrows = new List<string>(SavingThrows ?? Enumerable.Empty<string>());
            clone.Notes = new List<string>(Notes ?? Enumerable.Empty<string>());
            clone.Spells = new List<string>(Spells ?? Enumerable.Empty<string>());
            clone.Cantrips = (Cantrips ?? Enumerable.Empty<CantripDto>()).Select(c => new CantripDto
            {
                Cantrip = c.Cantrip,
                School = c.School,
                Description = c.Description,
                CastingTime = c.CastingTime,
                Range = c.Range,
                Duration = c.Duration,
                Components = new List<string>(c.Components ?? Enumerable.Empty<string>()),
                Material = c.Material
            }).ToList();
            clone.Weapons = (Weapons ?? Enumerable.Empty<WeaponDto>()).Select(w => new WeaponDto
            {
                Name = w.Name,
                Damage = w.Damage,
                DamageType = w.DamageType,
                Properties = w.Properties
            }).ToList();
            clone.Modifiers = new Dictionary<string, int>(Modifiers ?? new Dictionary<string, int>(), StringComparer.OrdinalIgnoreCase);

            return clone;
        }
    }
}
