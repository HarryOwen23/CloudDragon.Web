using System;
using CloudDragon.Application.DTOs;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Constants;
using Microsoft.AspNetCore.Components;

namespace CloudDragon.Web.Components.Pages
{
    /// <summary>
    /// Blazor component for prompt-based character generation.
    /// </summary>
    public partial class CharacterGenerator : ComponentBase
    {
        [Inject] private ICharacterService CharacterService { get; set; } = default!;
        [Inject] private ICharacterRepository CharacterRepository { get; set; } = default!;

        private string Prompt { get; set; } = string.Empty;
        private int Count { get; set; } = 1;
        private int Level { get; set; } = 1;
        private string? Race { get; set; }
        private string? ClassBias { get; set; }
        private string? SelectedBackgroundId { get; set; }

        private List<string> AllClasses { get; set; } = new();
        private List<BackgroundDto> Backgrounds { get; set; } = new();

        private List<CharacterDto> GeneratedCharacters { get; set; } = new();
        private bool IsLoading { get; set; }
        private string? ErrorMessage { get; set; }

        protected override async Task OnInitializedAsync()
        {
            AllClasses = CharacterRepository.GetAllClasses().ToList();
            Backgrounds = (await CharacterRepository.GetAllBackgroundsAsync()).ToList();
        }

        private async Task GenerateCharacters()
        {
            if (IsLoading) return;

            ErrorMessage = null;
            if (string.IsNullOrWhiteSpace(Prompt))
            {
                ErrorMessage = "Please enter a prompt.";
                return;
            }

            IsLoading = true;
            try
            {
                var results = await CharacterService.GenerateCharacterAsync(
                    prompt: Prompt.Trim(),
                    count: Math.Max(1, Count),
                    level: Level,
                    race: Race,
                    @class: ClassBias,
                    alignment: null,
                    setting: null);

                GeneratedCharacters = results?.Select(EnsureDefaults).ToList() ?? new List<CharacterDto>();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error generating characters: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ClearResults()
        {
            GeneratedCharacters.Clear();
            ErrorMessage = null;
        }

        private static CharacterDto EnsureDefaults(CharacterDto dto)
        {
            dto.Features ??= new List<string>();
            dto.Spells ??= new List<string>();
            dto.Cantrips ??= new List<CantripDto>();
            dto.Equipment ??= new List<string>();
            dto.Languages ??= new List<string>();
            dto.Weapons ??= new List<WeaponDto>();
            dto.Modifiers ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            dto.Stats ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var key in AbilityScoreKeys.Ordered)
            {
                if (!dto.Stats.ContainsKey(key))
                {
                    dto.Stats[key] = 10;
                }
            }
            return dto;
        }

        private static string Clean(string input) =>
            string.IsNullOrWhiteSpace(input) ? "-" : System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(input.Replace("_", " ").Trim());
    }
}
