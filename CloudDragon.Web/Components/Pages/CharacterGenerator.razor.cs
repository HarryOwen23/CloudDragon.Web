using System.Text.Json;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CloudDragon.Web.Components.Pages
{
    /// <summary>
    /// Blazor component for generating and managing D&D characters.
    /// </summary>
    public partial class CharacterGenerator : ComponentBase
    {
        [Inject] private ICharacterService CharacterService { get; set; }
        [Inject] private ICharacterRepository CharacterRepository { get; set; }
        [Inject] private IJSRuntime JS { get; set; }

        private string Prompt { get; set; } = string.Empty;

        // Advanced options
        private int Count { get; set; } = 1;
        private int? Level { get; set; }
        private string? Race { get; set; }
        private string? ClassBias { get; set; }
        private string? Alignment { get; set; }
        private string? Tone { get; set; }
        private string? Genre { get; set; }
        private string? MustInclude { get; set; }
        private string? Avoid { get; set; }
        private string? Setting { get; set; }

        private List<CharacterDto> GeneratedCharacters = new();
        private bool IsLoading;
        private string? ErrorMessage;

        private bool AdvancedOptionsOpen { get; set; }

        /// <summary>
        /// Returns true if any advanced option is set.
        /// </summary>
        private bool AnyAdvancedOptionSet =>
            Level.HasValue || !string.IsNullOrWhiteSpace(Race) || !string.IsNullOrWhiteSpace(ClassBias) ||
            !string.IsNullOrWhiteSpace(Alignment) || !string.IsNullOrWhiteSpace(Tone) ||
            !string.IsNullOrWhiteSpace(Genre) || !string.IsNullOrWhiteSpace(MustInclude) ||
            !string.IsNullOrWhiteSpace(Avoid) || !string.IsNullOrWhiteSpace(Setting) || Count != 1;

        /// <summary>
        /// Resets all advanced options to their default values.
        /// </summary>
        private void ResetAdvancedOptions()
        {
            Count = 1;
            Level = null;
            Race = ClassBias = Alignment = Tone = Genre = MustInclude = Avoid = Setting = null;
        }

        /// <summary>
        /// Generates characters using the current prompt and options.
        /// </summary>
        private async Task GenerateCharacters()
        {
            if (IsLoading) return;

            IsLoading = true;
            ErrorMessage = null;
            GeneratedCharacters = new();

            try
            {
                var trimmed = Prompt?.Trim();
                if (string.IsNullOrWhiteSpace(trimmed))
                {
                    ErrorMessage = "Please enter a prompt.";
                    return;
                }

                var result = await CharacterService.GenerateCharacterAsync(
                    prompt: trimmed,
                    count: Count,
                    tone: Tone,
                    genre: Genre,
                    mustInclude: MustInclude,
                    avoid: Avoid,
                    level: Level,
                    race: Race,
                    @class: ClassBias,
                    alignment: Alignment,
                    setting: Setting
                );
                GeneratedCharacters = result?.ToList() ?? new List<CharacterDto>();

                if (GeneratedCharacters is null || !GeneratedCharacters.Any())
                    ErrorMessage = "No characters were returned by the service.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error generating character(s): {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Clears all fields and resets advanced options.
        /// </summary>
        private void ClearAll()
        {
            Prompt = string.Empty;
            ResetAdvancedOptions();
            GeneratedCharacters = new();
            ErrorMessage = null;
        }

        private static string ToJsonPretty(CharacterDto dto)
        {
            var opts = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(dto, opts);
        }

        /// <summary>
        /// The selected class name for feature/spell lookup.
        /// </summary>
        [Parameter] public string ClassName { get; set; } = string.Empty;
        /// <summary>
        /// The selected feature level for class features.
        /// </summary>
        [Parameter] public int FeatureLevel { get; set; }

        private IEnumerable<string>? Features;
        private IEnumerable<string>? Equipment;
        private IEnumerable<string>? Spells;
        private IEnumerable<WeaponDto>? Weapons;
        private IEnumerable<ArmorDto>? Armor;
        private List<(string Id, string Name)> Backgrounds = new();
        private IEnumerable<string>? Subclasses;

        private string? SelectedBackgroundId;
        private string? SelectedSubclass;
        private string? SelectedArmor;
        private string? SelectedWeapon;

        private IEnumerable<string> ClassOptions => new List<string>
        {
            "Fighter", "Wizard", "Ranger", "Barbarian", "Rogue", "Cleric", "Monk", "Paladin",
            "Sorcerer", "Warlock", "Bard", "Druid", "Artificer"
        };

        private List<string> AllClasses = new();

        /// <summary>
        /// Loads initial data for classes, backgrounds, armor, weapons, and subclasses.
        /// </summary>
        protected override async Task OnInitializedAsync()
        {
            AllClasses = CharacterRepository.GetAllClasses().ToList();
            Backgrounds = (await CharacterRepository.GetAllBackgroundsAsync()).ToList();
            Armor = (await CharacterRepository.GetAllArmorAsync("")).ToList();
            Weapons = (await CharacterRepository.GetAllWeaponsAsync("")).ToList();
            Subclasses = !string.IsNullOrWhiteSpace(ClassBias)
                ? (await CharacterRepository.GetAllSubclassNamesAsync(ClassBias)).ToList()
                : new List<string>();
        }

        private void OnPresetSelected(ChangeEventArgs e)
        {
            Prompt = e.Value?.ToString() ?? "";
        }

        /// <summary>
        /// Saves the current template to local storage.
        /// </summary>
        private async Task SaveTemplate()
        {
            try
            {
                var template = new TemplateDto
                {
                    Prompt = Prompt,
                    Count = Count,
                    Level = Level,
                    Race = Race,
                    ClassBias = ClassBias,
                    Alignment = Alignment,
                    Tone = Tone,
                    Genre = Genre,
                    MustInclude = MustInclude,
                    Avoid = Avoid,
                    Setting = Setting,
                    SelectedBackgroundId = SelectedBackgroundId,
                    SelectedSubclass = SelectedSubclass,
                    SelectedArmor = SelectedArmor,
                    SelectedWeapon = SelectedWeapon
                };
                var json = JsonSerializer.Serialize(template);
                await JS.InvokeVoidAsync("localStorage.setItem", "characterTemplate", json);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to save template: {ex.Message}";
            }
        }

        /// <summary>
        /// Loads the template from local storage.
        /// </summary>
        private async Task LoadTemplate()
        {
            var json = await JS.InvokeAsync<string>("localStorage.getItem", "characterTemplate");
            if (!string.IsNullOrWhiteSpace(json))
            {
                var template = JsonSerializer.Deserialize<TemplateDto>(json);
                if (template != null)
                {
                    Prompt = template.Prompt;
                    Count = template.Count;
                    Level = template.Level;
                    Race = template.Race;
                    ClassBias = template.ClassBias;
                    Alignment = template.Alignment;
                    Tone = template.Tone;
                    Genre = template.Genre;
                    MustInclude = template.MustInclude;
                    Avoid = template.Avoid;
                    Setting = template.Setting;
                    SelectedBackgroundId = template.SelectedBackgroundId;
                    SelectedSubclass = template.SelectedSubclass;
                    SelectedArmor = template.SelectedArmor;
                    SelectedWeapon = template.SelectedWeapon;
                }
            }
        }

        private void ExportCharactersToJson()
        {
            if (GeneratedCharacters is null || !GeneratedCharacters.Any()) return;
            var json = JsonSerializer.Serialize(GeneratedCharacters, new JsonSerializerOptions { WriteIndented = true });
            // Use JS interop to trigger download, or show in a modal
        }

        private async Task OnClassChanged(ChangeEventArgs e)
        {
            ClassBias = e.Value?.ToString();
            Subclasses = !string.IsNullOrWhiteSpace(ClassBias)
                ? await CharacterRepository.GetAllSubclassNamesAsync(ClassBias)
                : Enumerable.Empty<string>();
            Armor = await CharacterRepository.GetAllArmorAsync("");
            Weapons = await CharacterRepository.GetAllWeaponsAsync("");
            Backgrounds = (await CharacterRepository.GetAllBackgroundsAsync()).ToList();
        }

        private async Task OnSubclassChanged(ChangeEventArgs e)
        {
            SelectedSubclass = e.Value?.ToString();
        }

        private async Task OnLevelChanged(ChangeEventArgs e)
        {
            if (int.TryParse(e.Value?.ToString(), out var lvl))
                FeatureLevel = lvl;
            await LoadOptions();
        }

        private CancellationTokenSource? _loadOptionsCts;

        private async Task LoadOptions()
        {
            _loadOptionsCts?.Cancel();
            _loadOptionsCts = new CancellationTokenSource();
            var token = _loadOptionsCts.Token;

            try
            {
                Features = await CharacterRepository.GetClassFeaturesAsync(ClassName, FeatureLevel);
                Equipment = await CharacterRepository.GetEquipmentByClassAsync(ClassName);
                Spells = await CharacterRepository.GetSpellsByClassAsync(ClassName, FeatureLevel);
                Subclasses = await CharacterRepository.GetAllSubclassNamesAsync(ClassName);
                Armor = await CharacterRepository.GetAllArmorAsync("");
                Weapons = await CharacterRepository.GetAllWeaponsAsync("");
                Backgrounds = (await CharacterRepository.GetAllBackgroundsAsync()).ToList();
            }
            catch (OperationCanceledException)
            {
                // Ignore cancellation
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

        private List<string> spells = new();
        private List<CantripDto> cantrips = new();

        // --- Optimized: Expose cleaned properties for markup ---
        /// <summary>
        /// Cleaned features for display.
        /// </summary>
        public IEnumerable<string> CleanedFeatures => Features?.Select(CleanupCosmosItem) ?? Enumerable.Empty<string>();
        /// <summary>
        /// Cleaned spells for display.
        /// </summary>
        public IEnumerable<string> CleanedSpells => spells?.Select(CleanupCosmosItem) ?? Enumerable.Empty<string>();
        /// <summary>
        /// Cleaned subclasses for display.
        /// </summary>
        public IEnumerable<string> CleanedSubclasses => Subclasses?.Select(CleanupCosmosItem) ?? Enumerable.Empty<string>();
        /// <summary>
        /// Cleaned class bias for display.
        /// </summary>
        public string CleanedClassBias => CleanupCosmosItem(ClassBias);
        /// <summary>
        /// Cleaned selected subclass for display.
        /// </summary>
        public string CleanedSelectedSubclass => CleanupCosmosItem(SelectedSubclass);

        // --- Add cleaned properties here ---
        /// <summary>
        /// Cleaned backgrounds for display.
        /// </summary>
        public IEnumerable<(string Id, string Name)> CleanedBackgrounds =>
            Backgrounds.Select(bg => (bg.Id, CleanupCosmosItem(bg.Name)));

        /// <summary>
        /// Cleaned armor for display.
        /// </summary>
        public IEnumerable<ArmorDto> CleanedArmor =>
            Armor?.Select(a => new ArmorDto
            {
                Name = CleanupCosmosItem(a.Name),
                ArmorClass = a.ArmorClass
            }) ?? Enumerable.Empty<ArmorDto>();

        /// <summary>
        /// Cleaned weapons for display.
        /// </summary>
        public IEnumerable<WeaponDto> CleanedWeapons =>
            Weapons?.Select(w => new WeaponDto
            {
                Name = CleanupCosmosItem(w.Name),
                Damage = CleanupCosmosItem(w.Damage),
                DamageType = CleanupCosmosItem(w.DamageType),
                Properties = CleanupCosmosItem(w.Properties)
            }) ?? Enumerable.Empty<WeaponDto>();

        private static string CleanupCosmosItem(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Remove parentheses and underscores
            var cleaned = input.Replace("_", " ")
                               .Replace("(", "")
                               .Replace(")", "");

            // Remove "Subclass", "Subclass_", or "Subclass " prefix (case-insensitive)
            cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"^Subclass[_\s]+", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            // Trim and capitalize each word
            var words = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                    words[i] = char.ToUpper(words[i][0]) + words[i][1..].ToLower();
            }

            return string.Join(" ", words).Trim();
        }

        private static string CleanupSubclassItem(string input)
        {
            var cleaned = CleanupCosmosItem(input);
            // Remove the first word (usually the class name)
            var words = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length > 1)
                return string.Join(" ", words.Skip(1));
            return cleaned;
        }

        /// <summary>
        /// Saves a character to the repository.
        /// </summary>
        private async Task SaveCharacter(CharacterDto character)
        {
            try
            {
                await CharacterRepository.AddAsync(character);
                // Optionally show a success message or update UI
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to save character: {ex.Message}";
            }
        }

        private static string CleanupBackgroundItem(string input)
        {
            // Use the same cleaning as CleanupCosmosItem, but do not remove the first word
            return CleanupCosmosItem(input);
        }

        private FeaturesDto? features;
    }
}