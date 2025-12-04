using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using CloudDragon.Application.DTOs;
using CloudDragon.Application.Services.StatGenerator;
using CloudDragon.Application.Interfaces;

namespace CloudDragon.Web.Components.Pages
{
    /// <summary>
    /// public class for manual character creation component.
    /// This will allow users to manually create a character by selecting
    /// and customizing various options.
    /// </summary>
    public partial class ManualCharacterCreator : ComponentBase
    {
        [Inject] private ICharacterRepository CharacterRepository { get; set; }
        [Inject] private CloudDragon.Application.Interfaces.IImageStorageService ImageStorageService { get; set; }

        // Stat mapping improvements
        private static readonly Dictionary<string, string> StatAbbreviations = new()
        {
            {"STR", nameof(CharacterDto.Stats) + "[Strength]"},
            {"DEX", nameof(CharacterDto.Stats) + "[Dexterity]"},
            {"CON", nameof(CharacterDto.Stats) + "[Constitution]"},
            {"INT", nameof(CharacterDto.Stats) + "[Intelligence]"},
            {"WIS", nameof(CharacterDto.Stats) + "[Wisdom]"},
            {"CHA", nameof(CharacterDto.Stats) + "[Charisma]"}
        };
        private static readonly Dictionary<string, string> StatFullNames = new()
        {
            {"Strength", "STR"},
            {"Dexterity", "DEX"},
            {"Constitution", "CON"},
            {"Intelligence", "INT"},
            {"Wisdom", "WIS"},
            {"Charisma", "CHA"}
        };
        private readonly string[] statNames = { "Strength", "Dexterity", "Constitution", "Intelligence", "Wisdom", "Charisma" };
        private CharacterDto character = new() { Level =1 };

        // Stat generation method enum
        private enum StatGenerationMethod { Manual, DiceRoll, PointBuy, StandardArray }
        private StatGenerationMethod selectedMethod = StatGenerationMethod.Manual;

        // Dropdown options
        private List<string> RaceOptions = new();
        private List<string> AlignmentOptions = new() { "Lawful Good", "Neutral Good", "Chaotic Good", "Lawful Neutral", "True Neutral", "Chaotic Neutral", "Lawful Evil", "Neutral Evil", "Chaotic Evil" };
        private List<string> BackgroundOptions = new() { "Acolyte", "Anthroponaut", "Arctic Explorer", "Charlatan", "Criminal", "Entertainer", "Folk Hero", "Gladiator", "Hermit", "Mage", "Noble", "Pirate", "Ranger", "Sailor", "Soldier", "Urban Bounty Hunter" };
        private List<string> ClassOptions = new();
        private List<string> SubclassOptions = new();

        // Info popups
        private string RaceInfo = "Select a race. Races grant ability score bonuses and unique traits.";
        private string ClassInfo = "Select a class. Classes determine your abilities and progression.";
        private string SubclassInfo = "Select a subclass. Subclasses provide specialized features.";
        private string BackgroundInfo = "Select a background. Backgrounds provide skills, proficiencies, and story hooks.";

        // Features & Spells
        private List<string> ClassFeatures = new();
        private List<string> SubclassFeatures = new();
        private List<string> Spells = new();
        private bool IsLoadingFeatures = false;
        private bool IsLoadingSubclassFeatures = false;
        private bool IsLoadingSpells = false;

        // Weapons
        private List<WeaponDto> weapons = new();
        private List<string> selectedWeapons = new();

        // Cantrips
        private List<CantripDto> Cantrips = new();
        private List<string> selectedCantrips = new();
        private bool IsLoadingCantrips = false;

        // Inputs for additional lists
        private string featsInput = "";
        private string languagesInput = "";
        private string equipmentInput = "";
        private string proficienciesInput = "";

        private List<(string Id, string Name)> Backgrounds = new();

        protected override async Task OnInitializedAsync()
        {
            foreach (var stat in statNames)
            {
                if (!character.Stats.ContainsKey(stat))
                    character.Stats[stat] = 1;
            }

            RaceOptions = CloudDragon.Application.Services.RaceModifierService.GetAllRaceNames().ToList();
            ClassOptions = CharacterRepository.GetAllClasses().ToList();
            weapons = (await CharacterRepository.GetAllWeaponsAsync("")).ToList();
            Cantrips = (await CharacterRepository.GetCantripsByClassAsync(character.Class ?? "")).Select(c => 
                {
                    c.Cantrip = CleanDisplayName(c.Cantrip);
                    return c;
                })
                .ToList();
            BackgroundOptions = (await CharacterRepository.GetAllBackgroundsAsync())
                .Where(bg => !string.IsNullOrEmpty(bg.Name))
                .Select(bg => CleanDisplayName(bg.Name))
                .ToList();
            await LoadDynamicOptions();
        }

        private int GetStat(string stat) => character.Stats.TryGetValue(stat, out var v) ? v : 1;
        private void SetStat(string stat, int value) => character.Stats[stat] = value;

        private void GenerateStats()
        {
            Dictionary<string, int> statsForPointBuy = new()
            {
                ["STR"] = Math.Clamp(character.Stats["Strength"], 8, 15),
                ["DEX"] = Math.Clamp(character.Stats["Dexterity"], 8, 15),
                ["CON"] = Math.Clamp(character.Stats["Constitution"], 8, 15),
                ["INT"] = Math.Clamp(character.Stats["Intelligence"], 8, 15),
                ["WIS"] = Math.Clamp(character.Stats["Wisdom"], 8, 15),
                ["CHA"] = Math.Clamp(character.Stats["Charisma"], 8, 15)
            };

            object statsObj = selectedMethod switch
            {
                StatGenerationMethod.DiceRoll => new DiceRollStatGenerator().GenerateStats(character.Race),
                StatGenerationMethod.PointBuy => new PointBuyStatGenerator().GenerateStats(statsForPointBuy, character.Race),
                StatGenerationMethod.StandardArray => new StandardArrayStatGenerator().GenerateStats(
                new Dictionary<string, int>
                {
                    ["STR"] = character.Stats.ContainsKey("Strength") ? character.Stats["Strength"] : 1,
                    ["DEX"] = character.Stats.ContainsKey("Dexterity") ? character.Stats["Dexterity"] : 1,
                    ["CON"] = character.Stats.ContainsKey("Constitution") ? character.Stats["Constitution"] : 1,
                    ["INT"] = character.Stats.ContainsKey("Intelligence") ? character.Stats["Intelligence"] : 1,
                    ["WIS"] = character.Stats.ContainsKey("Wisdom") ? character.Stats["Wisdom"] : 1,
                    ["CHA"] = character.Stats.ContainsKey("Charisma") ? character.Stats["Charisma"] : 1
                },
                character.Race
            ),
                _ => null
            };

            if (statsObj is Dictionary<string, int> stats)
            {
                foreach (var kvp in stats)
                {
                    string statName = kvp.Key switch
                    {
                        "STR" => "Strength",
                        "DEX" => "Dexterity",
                        "CON" => "Constitution",
                        "INT" => "Intelligence",
                        "WIS" => "Wisdom",
                        "CHA" => "Charisma",
                        _ => kvp.Key
                    };
                    character.Stats[statName] = kvp.Value;
                }
            }
            else if (statsObj is Dictionary<string, (int Score, int Modifier)> tupleStats)
            {
                foreach (var kvp in tupleStats)
                {
                    string statName = kvp.Key switch
                    {
                        "STR" => "Strength",
                        "DEX" => "Dexterity",
                        "CON" => "Constitution",
                        "INT" => "Intelligence",
                        "WIS" => "Wisdom",
                        "CHA" => "Charisma",
                        _ => kvp.Key
                    };
                    character.Stats[statName] = kvp.Value.Score;
                }
            }
        }

        private void HandleValidSubmit()
        {
            character.Feats = featsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            character.Languages = languagesInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            character.Equipment = equipmentInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            character.Proficiencies = proficienciesInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            character.Weapons = weapons.Where(w => selectedWeapons.Contains(w.Name)).ToList();

            var race = CloudDragon.Application.Services.RaceModifierService.GetRace(character.Race);
            foreach (var bonus in race.AbilityScoreBonuses)
            {
                string statName = bonus.Key switch
                {
                    "STR" => "Strength",
                    "DEX" => "Dexterity",
                    "CON" => "Constitution",
                    "INT" => "Intelligence",
                    "WIS" => "Wisdom",
                    "CHA" => "Charisma",
                    _ => null
                };
                if (statName != null)
                {
                    if (!character.Stats.ContainsKey(statName))
                        character.Stats[statName] = 0;
                    character.Stats[statName] += bonus.Value;
                }
            }
        }

        private bool IsManual => selectedMethod == StatGenerationMethod.Manual;
        private bool IsClassSelected => !string.IsNullOrEmpty(character.Class);

        private async Task OnClassChanged(ChangeEventArgs e)
        {
            character.Class = e.Value?.ToString() ?? "";
            SubclassOptions = (await CharacterRepository.GetAllSubclassNamesAsync(character.Class))
                .Select(ExtractSubclassName)
                .ToList();
            await LoadDynamicOptions();
        }

        private async Task OnSubclassChanged(ChangeEventArgs e)
        {
            character.Class = character.Class ?? "";
            character.Background = e.Value?.ToString() ?? "";
            await LoadDynamicOptions();
        }

        private async Task OnLevelChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var lvl))
                character.Level = lvl;
            await LoadDynamicOptions();
        }

        private async Task LoadDynamicOptions()
        {
            IsLoadingFeatures = true;
            IsLoadingSubclassFeatures = true;
            IsLoadingSpells = true;
            IsLoadingCantrips = true;

            ClassFeatures = (await CharacterRepository.GetClassFeaturesAsync(character.Class, character.Level)).ToList();
            IsLoadingFeatures = false;

            if (!string.IsNullOrWhiteSpace(character.Subclass))
            {
                SubclassFeatures = (await CharacterRepository.GetSubclassFeaturesAsync(character.Class, character.Subclass, character.Level)).ToList();
            }
            else
            {
                SubclassFeatures = new List<string>();
            }
            IsLoadingSubclassFeatures = false;

            if (IsSpellcastingClassOrSubclass(character.Class, character.Subclass))
            {
                Spells = (await CharacterRepository.GetSpellsByClassAsync(character.Class, character.Level))
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(CleanDisplayName)
                    .ToList();
                Cantrips = (await CharacterRepository.GetCantripsByClassAsync(character.Class))
                    .Select(c => 
                        {
                            c.Cantrip = CleanDisplayName(c.Cantrip);
                            return c;
                        })
                    .ToList();
            }
            else
            {
                Spells = new List<string>();
                Cantrips = new List<CantripDto>();
            }
            IsLoadingSpells = false;
            IsLoadingCantrips = false;
        }

        private void OnWeaponsChanged(ChangeEventArgs e)
        {
            var selected = e.Value as IEnumerable<string>;
            if (selected != null)
                selectedWeapons = selected.ToList();
        }

        private void OnCantripsChanged(ChangeEventArgs e)
        {
            var selected = e.Value as IEnumerable<string>;
            if (selected != null)
                selectedCantrips = selected.ToList();
        }

        private async Task OnRaceChanged(ChangeEventArgs e)
        {
            character.Race = e.Value?.ToString() ?? "";

            foreach (var stat in statNames)
            {
                if (!character.Stats.ContainsKey(stat))
                    character.Stats[stat] = 0;
            }

            var race = CloudDragon.Application.Services.RaceModifierService.GetRace(character.Race);
            foreach (var bonus in race.AbilityScoreBonuses)
            {
                string statName = bonus.Key switch
                {
                    "STR" => "Strength",
                    "DEX" => "Dexterity",
                    "CON" => "Constitution",
                    "INT" => "Intelligence",
                    "WIS" => "Wisdom",
                    "CHA" => "Charisma",
                    _ => null
                };
                if (statName != null)
                {
                    if (!character.Stats.ContainsKey(statName))
                        character.Stats[statName] = 0;
                    character.Stats[statName] += bonus.Value;
                }
            }

            await LoadDynamicOptions();
            StateHasChanged();
        }

        private string _selectedRace;
        public string SelectedRace
        {
            get => _selectedRace;
            set
            {
                _selectedRace = value;
                ApplyRaceBonuses();
            }
        }

        private void ApplyRaceBonuses()
        {
            foreach (var stat in statNames)
            {
                if (!character.Stats.ContainsKey(stat))
                    character.Stats[stat] = 0;
            }

            if (string.IsNullOrWhiteSpace(SelectedRace))
            {
                // Optionally reset bonuses or do nothing
                return;
            }

            var race = CloudDragon.Application.Services.RaceModifierService.GetRace(SelectedRace);
            foreach (var bonus in race.AbilityScoreBonuses)
            {
                string statName = bonus.Key switch
                {
                    "STR" => "Strength",
                    "DEX" => "Dexterity",
                    "CON" => "Constitution",
                    "INT" => "Intelligence",
                    "WIS" => "Wisdom",
                    "CHA" => "Charisma",
                    _ => null
                };
                if (statName != null)
                {
                    if (!character.Stats.ContainsKey(statName))
                        character.Stats[statName] = 0;
                    character.Stats[statName] += bonus.Value;
                }
            }
        }

        private static readonly HashSet<string> SpellcastingClasses = new()
        {
            "Bard", "Cleric", "Druid", "Sorcerer", "Warlock", "Wizard", "Artificer", "Paladin", "Ranger"
        };

        private static readonly Dictionary<string, HashSet<string>> SpellcastingSubclasses = new()
        {
            { "Fighter", new HashSet<string> { "EldritchKnight", "Eldritch_Knight" } },
            { "Rogue", new HashSet<string> { "ArcaneTrickster", "Arcane_Trickster" } }
        };

        private bool IsSpellcastingClassOrSubclass(string className, string subclassName = null)
        {
            if (SpellcastingClasses.Contains(className))
                return true;
            if (!string.IsNullOrEmpty(subclassName) &&
                SpellcastingSubclasses.TryGetValue(className, out var subclasses) &&
                subclasses.Contains(subclassName.Replace(" ", "").Replace("-", "").Replace("_", "")))
                return true;
            return false;
        }

        private static string ToTitleCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;
            return string.Join(" ",
                input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                     .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
        }

        private static string CleanSubclassName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            // Remove "subclass_" prefix if present
            var name = raw.StartsWith("subclass_", StringComparison.OrdinalIgnoreCase)
                ? raw.Substring("subclass_".Length)
                : raw;

            // Split by underscores
            var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "";

            // Capitalize each part
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = char.ToUpper(parts[i][0]) + parts[i][1..].ToLower();
            }
            return string.Join(" ", parts);
        }

        private static string CleanDisplayName(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;
            return string.Join(" ",
                input.Replace("_", " ").Replace("(", "").Replace(")", "")
                     .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                     .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
        }

        // Example usage after fetching SubclassDataDto
        private string GetBaseClassDisplay(SubclassDataDto subclassData)
        {
            return CleanDisplayName(subclassData.Class); // "Fighter"
        }

        private string GetSubclassDisplay(SubclassDataDto subclassData)
        {
            return CleanDisplayName(subclassData.Name); // "Champion"
        }

        private string CapitalizeFirst(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;
            return char.ToUpper(input[0]) + input.Substring(1);
        }

        private static string ExtractSubclassName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            var name = raw.StartsWith("subclass_", StringComparison.OrdinalIgnoreCase)
                ? raw.Substring("subclass_".Length)
                : raw;
            var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "";
            var subclassName = parts.Last();
            return CleanDisplayName(subclassName);
        }

        public string GetSubclassDisplay() =>
            string.IsNullOrWhiteSpace(character.Subclass) ? "—" : ExtractSubclassName(character.Subclass);

        // New: handle image upload via InputFile
        private async Task HandleSelectedImage(InputFileChangeEventArgs e)
        {
            var file = e.File;
            if (file == null) return;

            // Validate file size and type (client-side) - server validation should also be performed
            if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                // TODO: show validation message
                return;
            }
            if (file.Size > 5 * 1024 * 1024)
            {
                // TODO: show validation message
                return;
            }

            var buffer = new byte[file.Size];
            await file.OpenReadStream(5 * 1024 * 1024).ReadAsync(buffer);
            using var ms = new System.IO.MemoryStream(buffer);

            // Use a placeholder user id; in a real app, obtain from auth context
            var userId = string.IsNullOrWhiteSpace(character.UserId) ? "public" : character.UserId;
            var url = await ImageStorageService.SaveImageAsync(ms, file.Name, file.ContentType, userId);
            character.ArtworkUrl = url;

            StateHasChanged();
        }

        private async Task SaveProgress()
        {
            await LocalStorage.SetItemAsync("character-progress", character);
        }

        private async Task LoadProgress()
        {
            var saved = await LocalStorage.GetItemAsync<CharacterDto>("character-progress");
            if (saved != null)
            {
                character = saved;
                StateHasChanged();
            }
        }
    }
}