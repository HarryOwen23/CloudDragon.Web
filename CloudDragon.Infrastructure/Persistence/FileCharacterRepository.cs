using System.Text.Json;
using CloudDragon.Application.DTOs;
using CloudDragon.Application.Interfaces;

namespace CloudDragon.Infrastructure.Persistence
{
    /// <summary>
    /// File-backed repository for character data and 2014 reference resources.
    /// </summary>
    public class FileCharacterRepository : ICharacterRepository
    {
        private readonly string _backupRoot;

        public FileCharacterRepository(string? backupRoot = null)
        {
            _backupRoot = backupRoot ?? Path.Combine(AppContext.BaseDirectory, "Persistence", "Backups");
            _backupRoot = Path.GetFullPath(_backupRoot);
        }

        private string SafePath(params string[] parts)
        {
            var combined = Path.GetFullPath(Path.Combine(_backupRoot, Path.Combine(parts)));
            if (!combined.StartsWith(_backupRoot, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Attempted to access outside backup directory.");
            return combined;
        }

        private static JsonSerializerOptions SerializerOptions => new() { WriteIndented = true };

        /// <inheritdoc />
        public async Task<string> CreateAsync(CharacterDto character)
        {
            character.Id ??= Guid.NewGuid().ToString();
            await AddAsync(character);
            return character.Id;
        }

        /// <inheritdoc />
        public async Task AddAsync(CharacterDto character)
        {
            var dir = SafePath("Characters");
            Directory.CreateDirectory(dir);
            var path = SafePath("Characters", $"{character.Id}.json");
            var json = JsonSerializer.Serialize(character, SerializerOptions);
            await File.WriteAllTextAsync(path, json);
        }

        /// <inheritdoc />
        public async Task<CharacterDto?> GetByIdAsync(string id)
        {
            var path = SafePath("Characters", $"{id}.json");
            if (!File.Exists(path)) return null;
            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<CharacterDto>(json);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<CharacterDto>> GetAllAsync()
        {
            var dir = SafePath("Characters");
            if (!Directory.Exists(dir)) return Enumerable.Empty<CharacterDto>();
            var files = Directory.GetFiles(dir, "*.json");
            var results = new List<CharacterDto>();
            foreach (var file in files)
            {
                var json = await File.ReadAllTextAsync(file);
                var character = JsonSerializer.Deserialize<CharacterDto>(json);
                if (character != null) results.Add(character);
            }
            return results;
        }

        /// <inheritdoc />
        public async Task<bool> UpdateAsync(string id, CharacterDto updatedCharacter)
        {
            var path = SafePath("Characters", $"{id}.json");
            if (!File.Exists(path)) return false;
            updatedCharacter.Id = id;
            var json = JsonSerializer.Serialize(updatedCharacter, SerializerOptions);
            await File.WriteAllTextAsync(path, json);
            return true;
        }

        /// <inheritdoc />
        public Task<bool> DeleteAsync(string id)
        {
            var path = SafePath("Characters", $"{id}.json");
            if (!File.Exists(path)) return Task.FromResult(false);
            File.Delete(path);
            return Task.FromResult(true);
        }

        /// <inheritdoc />
        public Task<bool> ExistsAsync(string id)
        {
            var path = SafePath("Characters", $"{id}.json");
            return Task.FromResult(File.Exists(path));
        }

        /// <inheritdoc />
        public async Task<IEnumerable<CharacterDto>> GetAllByUserIdAsync(string userId)
        {
            var all = await GetAllAsync();
            return all.Where(c => string.Equals(c.UserId, userId, StringComparison.OrdinalIgnoreCase));
        }

        /// <inheritdoc />
        public IEnumerable<string> GetAllClasses()
        {
            if (!Directory.Exists(_backupRoot)) return Enumerable.Empty<string>();
            var classDirs = Directory.GetDirectories(_backupRoot)
                .Where(d => d.EndsWith("_Class_2014", StringComparison.OrdinalIgnoreCase));
            var names = classDirs.Select(d => Path.GetFileName(d).Replace("_Class_2014", ""));
            return names.Any() ? names : new[] { "Fighter", "Wizard", "Rogue", "Cleric" };
        }

        /// <inheritdoc />
        public Task<IEnumerable<string>> GetAllSubclassNamesAsync(string className)
        {
            var classDir = SafePath($"{className}_Class_2014");
            if (!Directory.Exists(classDir)) return Task.FromResult(Enumerable.Empty<string>());
            var subclasses = Directory.GetFiles(classDir, "subclass_*.json")
                .Select(f => Path.GetFileNameWithoutExtension(f).Replace("subclass_", ""));
            return Task.FromResult(subclasses);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<string>> GetClassFeaturesAsync(string className, int level)
        {
            var path = SafePath($"{className}_Class_2014", $"Class_{className}.json");
            if (!File.Exists(path)) return Enumerable.Empty<string>();
            var json = await File.ReadAllTextAsync(path);
            var features = JsonSerializer.Deserialize<List<string>>(json);
            return features ?? Enumerable.Empty<string>();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<string>> GetSubclassFeaturesAsync(string className, string subclassName, int level)
        {
            var path = SafePath($"{className}_Class_2014", $"Subclass_{className}_{subclassName}.json");
            if (!File.Exists(path)) return Enumerable.Empty<string>();
            var json = await File.ReadAllTextAsync(path);
            var subclass = JsonSerializer.Deserialize<SubclassDto>(json);
            return subclass?.Features?.Where(f => f.Level <= level).Select(f => f.Name) ?? Enumerable.Empty<string>();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<string>> GetEquipmentByClassAsync(string className)
        {
            var path = SafePath($"{className}_Class_2014", $"Equipment_{className}.json");
            if (!File.Exists(path)) return Enumerable.Empty<string>();
            var json = await File.ReadAllTextAsync(path);
            var equipment = JsonSerializer.Deserialize<List<string>>(json);
            return equipment ?? Enumerable.Empty<string>();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<string>> GetSpellsByClassAsync(string className, int level)
        {
            var path = SafePath($"{className}_Class_2014", $"{className}_Level_{level}_Spells.json");
            if (!File.Exists(path)) return Enumerable.Empty<string>();
            var json = await File.ReadAllTextAsync(path);
            try
            {
                var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("spells", out var arr))
                {
                    return arr.EnumerateArray()
                        .Select(sp => sp.TryGetProperty("name", out var n) ? n.GetString() ?? string.Empty : sp.GetString() ?? string.Empty)
                        .Where(s => !string.IsNullOrWhiteSpace(s));
                }
            }
            catch (JsonException)
            {
                // fall through to simple list
            }

            var spells = JsonSerializer.Deserialize<List<string>>(json);
            return spells ?? Enumerable.Empty<string>();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<CantripDto>> GetCantripsByClassAsync(string className)
        {
            var path = SafePath($"{className}_Class_2014", $"{className}_Cantrips.json");
            if (!File.Exists(path)) return Enumerable.Empty<CantripDto>();
            var json = await File.ReadAllTextAsync(path);
            var cantrips = JsonSerializer.Deserialize<List<CantripDto>>(json);
            return cantrips ?? Enumerable.Empty<CantripDto>();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WeaponDto>> GetAllWeaponsAsync(string weaponName)
        {
            var weapons = new List<WeaponDto>();
            var categories = new[]
            {
                "MartialMelee", "RangedMartial", "SimpleMelee", "SimpleRanged",
                "RenaissanceFirearms", "ModernFirearms", "FuturisticFirearms", "Explosives"
            };

            foreach (var category in categories)
            {
                var path = SafePath("Weapons", $"{category}.json");
                if (!File.Exists(path)) continue;
                var json = await File.ReadAllTextAsync(path);
                var items = JsonSerializer.Deserialize<List<WeaponDto>>(json);
                if (items != null) weapons.AddRange(items);
            }

            if (!string.IsNullOrWhiteSpace(weaponName))
            {
                weapons = weapons
                    .Where(w => w.Name.Contains(weaponName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return weapons;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<ArmorDto>> GetAllArmorAsync(string armorName)
        {
            var results = new List<ArmorDto>();
            var dir = SafePath("Armor");
            if (!Directory.Exists(dir)) return Enumerable.Empty<ArmorDto>();
            foreach (var file in Directory.GetFiles(dir, "*.json"))
            {
                var json = await File.ReadAllTextAsync(file);
                var items = JsonSerializer.Deserialize<List<ArmorDto>>(json);
                if (items != null) results.AddRange(items);
            }

            if (!string.IsNullOrWhiteSpace(armorName))
            {
                results = results.Where(a => a.Name.Contains(armorName, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return results;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<BackgroundDto>> GetAllBackgroundsAsync()
        {
            var dir = SafePath("Backgrounds");
            if (!Directory.Exists(dir)) return Enumerable.Empty<BackgroundDto>();
            var list = new List<BackgroundDto>();
            foreach (var file in Directory.GetFiles(dir, "*_Background.json"))
            {
                var json = await File.ReadAllTextAsync(file);
                var bg = JsonSerializer.Deserialize<BackgroundDto>(json);
                if (bg != null) list.Add(bg);
            }
            return list;
        }

        /// <inheritdoc />
        public Task<IEnumerable<string>> GetAllSpellcastingClassesAsync()
        {
            var classes = GetAllClasses();
            return Task.FromResult(classes.Where(c =>
                string.Equals(c, "Wizard", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c, "Cleric", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c, "Druid", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c, "Bard", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c, "Sorcerer", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c, "Warlock", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c, "Artificer", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c, "Paladin", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c, "Ranger", StringComparison.OrdinalIgnoreCase)));
        }
    }
}
