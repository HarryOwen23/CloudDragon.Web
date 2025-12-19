using CloudDragon.Application.DTOs;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Services;
using Microsoft.AspNetCore.Components;

namespace CloudDragon.Web.Components.Pages
{
    /// <summary>
    /// Blazor component for manual character creation.
    /// </summary>
    public partial class ManualCharacterCreator : ComponentBase
    {
        [Inject] private ICharacterRepository CharacterRepository { get; set; } = default!;

        private CharacterDto character = new();
        private List<string> RaceOptions = new();
        private List<string> ClassOptions = new();
        private List<string> BackgroundOptions = new();
        private string languagesInput = string.Empty;
        private string equipmentInput = string.Empty;
        private string SaveMessage = string.Empty;
        private string ValidationError = string.Empty;

        private static readonly string[] StatKeys = new[]
        {
            "Strength", "Dexterity", "Constitution", "Intelligence", "Wisdom", "Charisma"
        };

        protected override async Task OnInitializedAsync()
        {
            RaceOptions = RaceModifierService.GetAllRaceNames().ToList();
            ClassOptions = CharacterRepository.GetAllClasses().ToList();
            BackgroundOptions = (await CharacterRepository.GetAllBackgroundsAsync())
                .Select(b => b.Name)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .OrderBy(n => n)
                .ToList();

            foreach (var key in StatKeys)
            {
                if (!character.Stats.ContainsKey(key))
                    character.Stats[key] = 10;
            }
        }

        private async Task HandleValidSubmit()
        {
            if (!Validate())
            {
                return;
            }

            character.Languages = SplitInput(languagesInput);
            character.Equipment = SplitInput(equipmentInput);
            await CharacterRepository.AddAsync(character);
            SaveMessage = "Character saved locally.";
            ValidationError = string.Empty;
        }

        private void GenerateStandardArray()
        {
            var standard = new[] { 15, 14, 13, 12, 10, 8 };
            for (int i = 0; i < StatKeys.Length; i++)
            {
                character.Stats[StatKeys[i]] = standard[i];
            }
        }

        private static List<string> SplitInput(string input) =>
            input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(character.Name))
            {
                ValidationError = "Name is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(character.Race))
            {
                ValidationError = "Race is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(character.Class))
            {
                ValidationError = "Class is required.";
                return false;
            }
            if (character.Level < 1 || character.Level > 20)
            {
                ValidationError = "Level must be between 1 and 20.";
                return false;
            }
            foreach (var stat in StatKeys)
            {
                if (!character.Stats.TryGetValue(stat, out var val) || val < 1 || val > 30)
                {
                    ValidationError = $"Stat {stat} must be between 1 and 30.";
                    return false;
                }
            }

            ValidationError = string.Empty;
            return true;
        }
    }
}
