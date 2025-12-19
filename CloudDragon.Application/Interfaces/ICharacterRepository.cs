using CloudDragon.Application.DTOs;

namespace CloudDragon.Application.Interfaces
{
    public interface ICharacterRepository
    {
        Task<string> CreateAsync(CharacterDto character);
        Task AddAsync(CharacterDto character);
        Task<CharacterDto?> GetByIdAsync(string id);
        Task<IEnumerable<CharacterDto>> GetAllAsync();
        Task<bool> UpdateAsync(string id, CharacterDto updatedCharacter);
        Task<bool> DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
        Task<IEnumerable<CharacterDto>> GetAllByUserIdAsync(string userId);

        IEnumerable<string> GetAllClasses();
        Task<IEnumerable<string>> GetAllSubclassNamesAsync(string className);
        Task<IEnumerable<string>> GetClassFeaturesAsync(string className, int level);
        Task<IEnumerable<string>> GetSubclassFeaturesAsync(string className, string subclassName, int level);
        Task<IEnumerable<string>> GetEquipmentByClassAsync(string className);
        Task<IEnumerable<string>> GetSpellsByClassAsync(string className, int level);
        Task<IEnumerable<CantripDto>> GetCantripsByClassAsync(string className);
        Task<IEnumerable<WeaponDto>> GetAllWeaponsAsync(string weaponName);
        Task<IEnumerable<ArmorDto>> GetAllArmorAsync(string armorName);
        Task<IEnumerable<BackgroundDto>> GetAllBackgroundsAsync();
        Task<IEnumerable<string>> GetAllSpellcastingClassesAsync();
    }
}
