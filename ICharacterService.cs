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

        // Optional generation support
        Task<CharacterDto> GenerateCharacterAsync(string prompt);
    }
}
