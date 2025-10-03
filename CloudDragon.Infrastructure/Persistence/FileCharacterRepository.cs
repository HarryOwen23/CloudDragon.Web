using System.Collections.Generic;
using System.IO;        
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CloudDragon.Application.DTOs;
using CloudDragon.Application.Interfaces;

namespace CloudDragon.Infrastructure.Persistence
{
    public class FileCharacterRepository : ICharacterRepository
    {
        private readonly string _backupRoot;

        public FileCharacterRepository(string backupRoot = "..\\CloudDragon.Infrastructure\\Persistence\\Backups")
        {
            _backupRoot = backupRoot;
        }

        /// <summary>
        /// Weapons are stored in multiple files based on their categories.
        /// </summary>
        /// <param name="weaponName"></param>
        /// <returns></returns>
        public async Task<IEnumerable<WeaponDto>> GetAllWeaponsAsync(string weaponName)
        {
            var weapons = new List<WeaponDto>();
            var weaponFolders = new[]
            {
                "MartialMelee", "RangedMartial", "SimpleMelee", "SimpleRanged",
                "RenaissanceFirearms", "ModernFirearms", "FuturisticFirearms", "Explosives"
            };
            foreach (var folder in weaponFolders)
            {
                var filePath = Path.Combine(_backupRoot, "Weapons", $"{folder}.json");
                if (File.Exists(filePath))
                {
                    var json = await File.ReadAllTextAsync(filePath);
                    var items = JsonSerializer.Deserialize<List<WeaponDto>>(json);
                    if (items != null)
                        weapons.AddRange(items);
                }
            }
            if (!string.IsNullOrWhiteSpace(weaponName))
                weapons = weapons.Where(w => w.Name.Contains(weaponName, System.StringComparison.OrdinalIgnoreCase)).ToList();
            return weapons;
        }

        /// <summary>
        /// Backgrounds are stored in individual files.
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BackgroundDto>> GetAllBackgroundsAsync()
        {
            var backgrounds = new List<BackgroundDto>();
            var backgroundsDir = Path.Combine(_backupRoot, "Backgrounds");
            if (Directory.Exists(backgroundsDir))
            {
                foreach (var file in Directory.GetFiles(backgroundsDir, "*_Background.json"))
                {
                    var json = await File.ReadAllTextAsync(file);
                    var bg = JsonSerializer.Deserialize<BackgroundDto>(json);
                    if (bg != null)
                        backgrounds.Add(bg);
                }
            }
            return backgrounds;
        }

        /// <summary>
        /// Classes are stored in folders named {ClassName}_Class_2014
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetAllClasses()
        {
            var classDirs = Directory.GetDirectories(_backupRoot)
                .Where(d => d.EndsWith("_Class_2014"));
            var classNames = classDirs.Select(d => Path.GetFileName(d).Replace("_Class_2014", ""));
            return classNames;
        }

        /// <summary>
        /// Subclasses are stored in files named subclass_{SubclassName}.json within the class folder.
        /// </summary>
        /// <param name="className"></param>
        /// <returns></returns>
        public async Task<IEnumerable<string>> GetAllSubclassNamesAsync(string className)
        {
            var subclassNames = new List<string>();
            var classDir = Path.Combine(_backupRoot, $"{className}_Class_2014");
            if (Directory.Exists(classDir))
            {
                foreach (var file in Directory.GetFiles(classDir, "subclass_*.json"))
                {
                    var name = Path.GetFileNameWithoutExtension(file).Replace("subclass_", "");
                    subclassNames.Add(name);
                }
            }
            return subclassNames;
        }

        /// <summary>
        /// Cantrips are stored in files named {ClassName}_Cantrips.json within the class folder.
        /// </summary>
        /// <param name="className"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CantripDto>> GetCantripsByClassAsync(string className)
        {
            var cantrips = new List<CantripDto>();
            var filePath = Path.Combine(_backupRoot, $"{className}_Class_2014", $"{className}_Cantrips.json");
            if (File.Exists(filePath))
            {
                var json = await File.ReadAllTextAsync(filePath);
                var items = JsonSerializer.Deserialize<List<CantripDto>>(json);
                if (items != null)
                    cantrips.AddRange(items);
            }
            return cantrips;
        }

        /// <summary>
        /// Spells are stored in files named {ClassName}_Level_{Level}_Spells.json within the class folder.
        /// </summary>
        /// <param name="className"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public async Task<IEnumerable<SpellDto>> GetSpellsByClassAsync(string className, int level)
        {
            var classFolder = Path.Combine(_backupRoot, $"{className}_Class_2014");
            var fileName = $"{className}_Level_{level}_Spells.json";
            var filePath = Path.Combine(classFolder, fileName);
            if (!File.Exists(filePath))
                return Enumerable.Empty<SpellDto>();

            var json = await File.ReadAllTextAsync(filePath);
            using var doc = JsonDocument.Parse(json);
            var spellsElement = doc.RootElement.GetProperty("spells");
            var spells = new List<SpellDto>();
            foreach (var spellJson in spellsElement.EnumerateArray())
            {
                var spell = new SpellDto
                {
                    Name = spellJson.TryGetProperty("name", out var nameProp) ? nameProp.GetString() : spellJson.GetProperty("spell").GetString(),
                    School = spellJson.GetProperty("school").GetString(),
                    CastingTime = spellJson.GetProperty("casting_time").GetString(),
                    Range = spellJson.GetProperty("range").GetString(),
                    Duration = spellJson.GetProperty("duration").GetString(),
                    Components = spellJson.GetProperty("components").EnumerateArray().Select(c => c.GetString()).ToList(),
                    Description = spellJson.GetProperty("description").GetString()
                };
                spells.Add(spell);
            }
            return spells;
        }
    }
}
