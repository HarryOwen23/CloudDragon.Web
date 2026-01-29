using System.Linq;
using CloudDragon.Application.DTOs;
using CloudDragon.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CloudDragon.Application.Services
{
    /// <summary>
    /// Simple character service that can persist characters and generate lightweight stubs.
    /// </summary>
    public class CharacterService : ICharacterService
    {
        private readonly ICharacterRepository _repository;
        private readonly IDiceRoller _diceRoller;
        private readonly IStatBuilder _statBuilder;
        private readonly ILogger<CharacterService>? _logger;

        public CharacterService(
            ICharacterRepository repository,
            IDiceRoller diceRoller,
            IStatBuilder statBuilder,
            ILogger<CharacterService>? logger = null)
        {
            _repository = repository;
            _diceRoller = diceRoller;
            _statBuilder = statBuilder;
            _logger = logger;
        }

        public async Task<string> CreateCharacterAsync(CharacterDto characterDto)
        {
            var id = await _repository.CreateAsync(characterDto);
            _logger?.LogInformation("Created character {CharacterId}", id);
            return id;
        }

        public async Task<CharacterDto?> GetCharacterByIdAsync(string id)
        {
            var result = await _repository.GetByIdAsync(id);
            _logger?.LogDebug("Fetched character {CharacterId} (found={Found})", id, result != null);
            return result;
        }

        public async Task<IEnumerable<CharacterDto>> GetAllCharactersAsync()
        {
            var results = await _repository.GetAllAsync();
            var count = results.Count();
            _logger?.LogInformation("Fetched {Count} character(s)", count);
            return results;
        }

        public async Task<bool> UpdateCharacterAsync(string id, CharacterDto updatedCharacterDto)
        {
            var success = await _repository.UpdateAsync(id, updatedCharacterDto);
            _logger?.LogInformation("Updated character {CharacterId} success={Success}", id, success);
            return success;
        }

        public async Task<bool> DeleteCharacterAsync(string id)
        {
            var success = await _repository.DeleteAsync(id);
            _logger?.LogInformation("Deleted character {CharacterId} success={Success}", id, success);
            return success;
        }

        public async Task<IEnumerable<CharacterDto>> GenerateCharacterAsync(
            string prompt,
            int count = 1,
            string? tone = null,
            string? genre = null,
            string? mustInclude = null,
            string? avoid = null,
            int? level = null,
            string? race = null,
            string? @class = null,
            string? alignment = null,
            string? setting = null)
        {
            var results = new List<CharacterDto>();
            var targetCount = Math.Max(1, count);
            _logger?.LogInformation("Generating {Count} character(s) for prompt '{Prompt}'", targetCount, prompt);
            for (var i = 0; i < targetCount; i++)
            {
                var stats = _statBuilder.BuildRolled(_diceRoller);
                var character = new CharacterDto
                {
                    Name = BuildName(prompt, i),
                    Race = string.IsNullOrWhiteSpace(race) ? "Human" : race,
                    Class = string.IsNullOrWhiteSpace(@class) ? "Fighter" : @class,
                    Alignment = string.IsNullOrWhiteSpace(alignment) ? "Neutral" : alignment,
                    Level = level ?? 1,
                    Backstory = BuildBackstory(prompt, tone, genre, mustInclude, avoid, setting),
                    Stats = stats,
                    Traits = new List<string> { "Brave", "Curious", "Loyal" }
                };

                results.Add(character);
            }

            _logger?.LogDebug("Generated {GeneratedCount} characters", results.Count);
            return await Task.FromResult(results);
        }

        private static string BuildName(string prompt, int index)
        {
            var baseName = string.IsNullOrWhiteSpace(prompt)
                ? "Adventurer"
                : (prompt.Split(' ').FirstOrDefault()?.Trim() ?? "Adventurer");
            return index == 0 ? baseName : $"{baseName}-{index + 1}";
        }

        private static string BuildBackstory(string prompt, string? tone, string? genre, string? mustInclude, string? avoid, string? setting)
        {
            var pieces = new List<string>();
            if (!string.IsNullOrWhiteSpace(prompt)) pieces.Add($"Concept: {prompt}");
            if (!string.IsNullOrWhiteSpace(setting)) pieces.Add($"Setting: {setting}");
            if (!string.IsNullOrWhiteSpace(tone)) pieces.Add($"Tone: {tone}");
            if (!string.IsNullOrWhiteSpace(genre)) pieces.Add($"Genre: {genre}");
            if (!string.IsNullOrWhiteSpace(mustInclude)) pieces.Add($"Key: {mustInclude}");
            if (!string.IsNullOrWhiteSpace(avoid)) pieces.Add($"Avoid: {avoid}");
            return pieces.Count == 0 ? "A fledgling hero sets out on their first quest." : string.Join(" | ", pieces);
        }
    }
}
