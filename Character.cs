namespace CloudDragon.Domain.Entities
{
    public class Character
    {
        public string Id { get; private set; } = Guid.NewGuid().ToString();
        public string Name { get; private set; }
        public string Race { get; private set; }
        public string Class { get; private set; }
        public int Level { get; private set; }

        public int? Age { get; private set; }
        public string Mood { get; private set; }

        public string Appearance { get; private set; }
        public string Personality { get; private set; }
        public string Ideals { get; private set; }
        public string Bonds { get; private set; }
        public string Backstory { get; private set; }
        public string FlavorText { get; private set; }

        public string ArtworkUrl { get; private set; }

        public int HP { get; private set; }
        public int AC { get; private set; }

        public IReadOnlyDictionary<string, int> Stats => _stats;
        private readonly Dictionary<string, int> _stats = new();

        public IReadOnlyList<string> Abilities => _abilities;
        private readonly List<string> _abilities = new();

        public IReadOnlyList<string> Feats => _feats;
        private readonly List<string> _feats = new();

        public IReadOnlyList<string> Inventory => _inventory;
        private readonly List<string> _inventory = new();

        public IReadOnlyList<string> Traits => _traits;
        private readonly List<string> _traits = new();

        // Factory or constructor for controlled creation
        public static Character Create(
            string name,
            string race,
            string @class,
            int level,
            int hp,
            int ac)
        {
            return new Character
            {
                Name = name,
                Race = race,
                Class = @class,
                Level = level,
                HP = hp,
                AC = ac
            };
        }

        // Private constructor to force use of factory
        private Character() { }
    }
}
