using CloudDragon.Application.DTOs;

namespace CloudDragon.Application.Interfaces
{
    public interface ICharacterService
    {
        Task<string> CreateCharacterAsync(CharacterDto characterDto);
        Task<CharacterDto?> GetCharacterByIdAsync(string id);
        Task<IEnumerable<CharacterDto>> GetAllCharactersAsync();
        Task<bool> UpdateCharacterAsync(string id, CharacterDto updatedCharacterDto);
        Task<bool> DeleteCharacterAsync(string id);

        Task<IEnumerable<CharacterDto>> GenerateCharacterAsync(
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
            string? setting = null);
    }
}
