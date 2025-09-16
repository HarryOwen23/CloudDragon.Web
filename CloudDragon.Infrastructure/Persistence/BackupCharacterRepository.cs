using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CloudDragon.Application.DTOs;
using CloudDragon.Application.Interfaces;
using System;


namespace.CloudDragon.Infrastructure.Persistence
{
    /// <summary>
    /// Repository for managing character, class, subclass, spell, equipment, and background data
    /// using file-based backups. Provides secure access and querying for Blazor applications.
    /// </summary>
    public class BackupCharacterRepository : ICharacterRepository
    {
        private readonly string _backupFolder;

        /// <summary>
        /// Initializes a new instance of the <see cref="BackupCharacterRepository"/> class.
        /// </summary>
        /// <param name="backupFolder">The root folder for backups.</param>
        public BackupCharacterRepository(string backupFolder)
        {
            _backupFolder = Path.GetFullPath(backupFolder);
        }

        /// <summary>
        /// Sanitizes a file name to prevent path traversal and injection.
        /// </summary>
        /// <param name="input">The input string to sanitize.</param>
        /// <returns>A safe file name string.</returns>
        /// <exception cref="ArgumentException">Thrown if input is empty or null.</exception>
        private string SanitizeFileName(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) throw new ArgumentException("Input cannot be empty.");
            var safe = Regex.Replace(input, @"[^a-zA-Z0-9_\-\.]", "");
            if (safe.Length > 100) safe = safe.Substring(0, 100);
            return safe;
        }

        /// <summary>
        /// Builds a safe path inside the backup folder.
        /// </summary>
        /// <param name="parts">Path parts to combine.</param>
        /// <returns>Full safe path.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown if path escapes backup folder.</exception>
        private string SafePath(params string[] parts)
        {
            var safeParts = parts.Select(SanitizeFileName).ToArray();
            var combined = Path.Combine(_backupFolder, Path.Combine(safeParts));
            var fullPath = Path.GetFullPath(combined);
            if (!fullPath.StartsWith(_backupFolder, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Attempted access outside backup directory.");
            return fullPath;
        }

        /// <summary>
        /// Reads and deserializes a JSON file.
        /// </summary>
        private async Task<T?> ReadJsonFileAsync<T>(string filePath)
        {
            if (!File.Exists(filePath)) return default;
            var json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<T>(json);
        }

        /// <summary>
        /// Serializes and writes an object to a JSON file.
        /// </summary>
        private async Task WriteJsonFileAsync<T>(string filePath, T obj)
        {
            var json = JsonSerializer.Serialize(obj, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(filePath, json);
        }

        /// <inheritdoc/>
        public async Task<string> CreateAsync(CharacterDto character)
        {
            character.Id ??= Guid.NewGuid().ToString();
            await AddAsync(character);
            return character.Id;
        }

        /// <inheritdoc/>
        public async Task AddAsync(CharacterDto character)
        {
            var dir = SafePath("Characters");
            Directory.CreateDirectory(dir);
            var filePath = SafePath("Characters", $"{character.Id}.json");
            await WriteJsonFileAsync(filePath, character);
        }

        /// <inheritdoc/>
        public async Task<CharacterDto?> GetByIdAsync(string id)
        {
            var filePath = SafePath("Characters", $"{id}.json");
            return await ReadJsonFileAsync<CharacterDto>(filePath);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CharacterDto>> GetAllAsync()
        {
            var dir = SafePath("Characters");
            if (!Directory.Exists(dir)) return Enumerable.Empty<CharacterDto>();
            var files = Directory.GetFiles(dir, "*.json");
            var characters = new List<CharacterDto>();
            foreach (var file in files)
            {
                var character = await ReadJsonFileAsync<CharacterDto>(file);
                if (character != null) characters.Add(character);
            }
            return characters;
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateAsync(string id, CharacterDto updatedCharacter)
        {
            var filePath = SafePath("Characters", $"{id}.json");
            if (!File.Exists(filePath)) return false;
            await WriteJsonFileAsync(filePath, updatedCharacter);
            return true;
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteAsync(string id)
        {
            var filePath = SafePath("Characters", $"{id}.json");
            if (!File.Exists(filePath)) return false;
            File.Delete(filePath);
            return true;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(string id)
        {
            var filePath = SafePath("Characters", $"{id}.json");
            return File.Exists(filePath);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CharacterDto>> GetaAllByUserIdAsync(string userId)
        {
            var all = await GetAllAsync();
            return all.Where(c => c.UserId == userId);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<string>> GetClassFeaturesAsync(string className, int level)
        {
            var filePath = SafePath($"{className}_Class_2014", $"Class_{className}.json");
            var features = await ReadJsonFileAsync<List<string>>(filePath);
            return features ?? Enumerable.Empty<string>();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<string>> GetSubclassFeaturesAsync(string className, string subclassName, int level)
        {
            var filePath = SafePath($"{className}_Class_2014", $"Subclass_{className}_{subclassName}.json");
            var features = await ReadJsonFileAsync<List<string>>(filePath);
            return features ?? Enumerable.Empty<string>();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<string>> GetEquipmentByClassAsync(string className)
        {
            var filePath = SafePath($"{className}_Class_2014", $"Equipment_{className}.json");
            var equipment = await ReadJsonFileAsync<List<string>>(filePath);
            return equipment ?? Enumerable.Empty<string>();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<string>> GetSpellsByClassAsync(string className, int level)
        {
            var filePath = SafePath($"{className}_Class_2014", $"{className}_Level_{level}_Spells.json");
            var spells = await ReadJsonFileAsync<List<string>>(filePath);
            return spells ?? Enumerable.Empty<string>();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<WeaponDto>> GetAllWeaponsAsync(string weaponName)
        {
            var weaponsDir = SafePath("Weapons");
            if (!Directory.Exists(weaponsDir)) return Enumerable.Empty<WeaponDto>();
            var files = Directory.GetFiles(weaponsDir, "*.json");
            var results = new List<WeaponDto>();
            foreach (var file in files)
            {
                var weapons = await ReadJsonFileAsync<List<WeaponDto>>(file);
                if (weapons != null)
                    results.AddRange(weapons.Where(w => w.Name.Contains(weaponName, StringComparison.OrdinalIgnoreCase)));
            }
            return results;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<ArmorDto>> GetAllArmorAsync(string armorName)
        {
            var armorDir = SafePath("Armor");
            if (!Directory.Exists(armorDir)) return Enumerable.Empty<ArmorDto>();
            var files = Directory.GetFiles(armorDir, "*.json");
            var results = new List<ArmorDto>();
            foreach (var file in files)
            {
                var armors = await ReadJsonFileAsync<List<ArmorDto>>(file);
                if (armors != null)
                    results.AddRange(armors.Where(a => a.Name.Contains(armorName, StringComparison.OrdinalIgnoreCase)));
            }
            return results;
        }

        /// <summary>
        /// Gets all subclass names for a given class.
        /// </summary>
        public async Task<IEnumerable<string>> GetAllSubclassNamesAsync(string className)
        {
            var dir = SafePath($"{className}_Class_2014");
            if (!Directory.Exists(dir)) return Enumerable.Empty<string>();
            var files = Directory.GetFiles(dir, $"Subclass_{className}_*.json");
            return files.Select(f => Path.GetFileNameWithoutExtension(f).Replace($"Subclass_{className}_", ""));
        }

        /// <summary>
        /// Gets details for a specific subclass.
        /// </summary>
        public async Task<SubclassDto?> GetSubclassDetailsAsync(string className, string subclassName)
        {
            var filePath = SafePath($"{className}_Class_2014", $"Subclass_{className}_{subclassName}.json");
            if (!File.Exists(filePath)) return null;
            var json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<SubclassDto>(json);
        }

        /// <summary>
        /// Gets all subclasses for a given class.
        /// </summary>
        public async Task<IEnumerable<SubclassDto>> GetAllSubclassesAsync(string className)
        {
            var dir = SafePath($"{className}_Class_2014");
            if (!Directory.Exists(dir)) return Enumerable.Empty<SubclassDto>();
            var files = Directory.GetFiles(dir, $"Subclass_{className}_*.json");
            var result = new List<SubclassDto>();
            foreach (var file in files)
            {
                var subclass = await ReadJsonFileAsync<SubclassDto>(file);
                if (subclass != null) result.Add(subclass);
            }
            return result;
        }

        /// <summary>
        /// Searches subclasses by name or feature.
        /// </summary>
        public async Task<IEnumerable<SubclassDto>> SearchSubclassesAsync(string className, string searchTerm)
        {
            var subclasses = await GetAllSubclassesAsync(className);
            return subclasses.Where(s =>
                (s.Name?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (s.Features?.Any(f => f.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                      f.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ?? false));
        }

        /// <summary>
        /// Gets all features for a specific subclass.
        /// </summary>
        public async Task<IEnumerable<SubclassFeatureDto>> GetAllFeaturesForSubclassAsync(string className, string subclassName)
        {
            var subclass = await GetSubclassDetailsAsync(className, subclassName);
            return subclass?.Features ?? Enumerable.Empty<SubclassFeatureDto>();
        }

        /// <summary>
        /// Gets features for a subclass at a specific level.
        /// </summary>
        public async Task<IEnumerable<SubclassFeatureDto>> GetFeaturesForSubclassAtLevelAsync(string className, string subclassName, int level)
        {
            var features = await GetAllFeaturesForSubclassAsync(className, subclassName);
            return features.Where(f => f.Level == level);
        }

        /// <summary>
        /// Gets a specific feature by name for a subclass.
        /// </summary>
        public async Task<SubclassFeatureDto?> GetFeatureByNameAsync(string className, string subclassName, string featureName)
        {
            var features = await GetAllFeaturesForSubclassAsync(className, subclassName);
            return features.FirstOrDefault(f => f.Name.Equals(featureName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Searches features within a subclass by name or description.
        /// </summary>
        public async Task<IEnumerable<SubclassFeatureDto>> SearchFeaturesInSubclassAsync(string className, string subclassName, string searchTerm)
        {
            var features = await GetAllFeaturesForSubclassAsync(className, subclassName);
            return features.Where(f =>
                (f.Name?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (f.Description?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        /// <summary>
        /// Gets all features for all subclasses of a class.
        /// </summary>
        public async Task<IEnumerable<SubclassFeatureDto>> GetAllFeaturesForClassAsync(string className)
        {
            var subclasses = await GetAllSubclassesAsync(className);
            return subclasses.SelectMany(s => s.Features ?? Enumerable.Empty<SubclassFeatureDto>());
        }

        /// <summary>
        /// Gets all available spell levels for a class.
        /// </summary>
        public async Task<IEnumerable<int>> GetAvailableSpellLevelsForClassAsync(string className)
        {
            var classDir = SafePath($"{className}_Class_2014");
            if (!Directory.Exists(classDir)) return Enumerable.Empty<int>();
            var files = Directory.GetFiles(classDir, $"{className}_Level_*_Spells.json");
            var levels = new List<int>();
            foreach (var file in files)
            {
                var match = Regex.Match(file, $@"{className}_Level_(\d+)_Spells\.json$");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int level))
                    levels.Add(level);
            }
            return levels.OrderBy(l => l);
        }

        /// <summary>
        /// Gets all spells for a class, grouped by level.
        /// </summary>
        public async Task<Dictionary<int, List<string>>> GetAllSpellsForClassAsync(string className)
        {
            var classDir = SafePath($"{className}_Class_2014");
            if (!Directory.Exists(classDir)) return new();
            var files = Directory.GetFiles(classDir, $"{className}_Level_*_Spells.json");
            var result = new Dictionary<int, List<string>>();
            foreach (var file in files)
            {
                var match = Regex.Match(file, $@"{className}_Level_(\d+)_Spells\.json$");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int level))
                {
                    var spells = await ReadJsonFileAsync<List<string>>(file) ?? new();
                    result[level] = spells;
                }
            }
            return result;
        }

        /// <summary>
        /// Gets cantrips for a class.
        /// </summary>
        public async Task<IEnumerable<string>> GetCantripsForClassAsync(string className)
        {
            var filePath = SafePath($"{className}_Class_2014", $"{className}_Cantrips.json");
            var cantrips = await ReadJsonFileAsync<List<string>>(filePath);
            return cantrips ?? Enumerable.Empty<string>();
        }

        /// <summary>
        /// Searches spells by name for a class.
        /// </summary>
        public async Task<IEnumerable<string>> SearchSpellsForClassAsync(string className, string searchTerm)
        {
            var allSpells = await GetAllSpellsForClassAsync(className);
            return allSpells.Values.SelectMany(list => list)
                .Where(spell => spell.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Lists all classes with spell files.
        /// </summary>
        public IEnumerable<string> GetAllSpellcastingClasses()
        {
            if (!Directory.Exists(_backupFolder)) return Enumerable.Empty<string>();
            return Directory.GetDirectories(_backupFolder)
                .Select(dir => Path.GetFileName(dir))
                .Where(name => name.EndsWith("_Class_2014"));
        }

        /// <summary>
        /// Gets all backgrounds.
        /// </summary>
        public async Task<IEnumerable<(string Id, string Name)>> GetAllBackgroundsAsync()
        {
            var dir = SafePath("Backgrounds");
            if (!Directory.Exists(dir)) return Enumerable.Empty<(string, string)>();
            var files = Directory.GetFiles(dir, "*_Background.json");
            var backgrounds = new List<(string, string)>();
            foreach (var file in files)
            {
                var background = await ReadJsonFileAsync<BackgroundDto>(file);
                if (background != null)
                    backgrounds.Add((background.Id, background.Name));
            }
            return backgrounds;
        }
    }
}