using CloudDragon.Application.DTOs;
using CloudDragon.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CloudDragon.Infrastructure.Persistence
{
    /// <summary>
    /// Repository that attempts operations using a primary repository (e.g., Cosmos DB)
    /// and falls back to a backup repository (e.g., file-based) if the primary fails.
    /// </summary>
    public class FallbackCharacterRepository : ICharacterRepository
    {
        private readonly ICharacterRepository _primary;
        private readonly ICharacterRepository _backup;

        public FallbackCharacterRepository(ICharacterRepository primary, ICharacterRepository backup)
        {
            _primary = primary;
            _backup = backup;
        }

        public IEnumerable<string> GetAllClasses()
        {
            try { return _primary.GetAllClasses(); }
            catch { return _backup.GetAllClasses(); }
        }

        public async Task<string> CreateAsync(CharacterDto character)
        {
            try { return await _primary.CreateAsync(character); }
            catch { return await _backup.CreateAsync(character); }
        }

        public async Task AddAsync(CharacterDto character)
        {
            try { await _primary.AddAsync(character); }
            catch { await _backup.AddAsync(character); }
        }

        public async Task<CharacterDto?> GetByIdAsync(string id)
        {
            try
            {
                var result = await _primary.GetByIdAsync(id);
                if (result != null) return result;
            }
            catch { }
            return await _backup.GetByIdAsync(id);
        }

        public async Task<IEnumerable<CharacterDto>> GetAllAsync()
        {
            try
            {
                var result = await _primary.GetAllAsync();
                if (result != null && result.Any()) return result;
            }
            catch { }
            return await _backup.GetAllAsync();
        }

        public async Task<bool> UpdateAsync(string id, CharacterDto updatedCharacter)
        {
            try { return await _primary.UpdateAsync(id, updatedCharacter); }
            catch { return await _backup.UpdateAsync(id, updatedCharacter); }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            try { return await _primary.DeleteAsync(id); }
            catch { return await _backup.DeleteAsync(id); }
        }

        public async Task<bool> ExistsAsync(string id)
        {
            try { return await _primary.ExistsAsync(id); }
            catch { return await _backup.ExistsAsync(id); }
        }

        public async Task<IEnumerable<CharacterDto>> GetAllByUserIdAsync(string userId)
        {
            try
            {
                var result = await _primary.GetAllByUserIdAsync(userId);
                if (result != null && result.Any()) return result;
            }
            catch { }
            return await _backup.GetAllByUserIdAsync(userId);
        }

        public async Task<IEnumerable<string>> GetClassFeaturesAsync(string className, int level)
        {
            try { return await _primary.GetClassFeaturesAsync(className, level); }
            catch { return await _backup.GetClassFeaturesAsync(className, level); }
        }

        public async Task<IEnumerable<string>> GetSubclassFeaturesAsync(string className, string subclassName, int level)
        {
            try { return await _primary.GetSubclassFeaturesAsync(className, subclassName, level); }
            catch { return await _backup.GetSubclassFeaturesAsync(className, subclassName, level); }
        }

        public async Task<IEnumerable<string>> GetEquipmentByClassAsync(string className)
        {
            try { return await _primary.GetEquipmentByClassAsync(className); }
            catch { return await _backup.GetEquipmentByClassAsync(className); }
        }

        public async Task<IEnumerable<string>> GetSpellsByClassAsync(string className, int level)
        {
            try { return await _primary.GetSpellsByClassAsync(className, level); }
            catch { return await _backup.GetSpellsByClassAsync(className, level); }
        }

        public async Task<IEnumerable<WeaponDto>> GetAllWeaponsAsync(string weaponName)
        {
            try { return await _primary.GetAllWeaponsAsync(weaponName); }
            catch { return await _backup.GetAllWeaponsAsync(weaponName); }
        }

        public async Task<IEnumerable<ArmorDto>> GetAllArmorAsync(string armorName)
        {
            try { return await _primary.GetAllArmorAsync(armorName); }
            catch { return await _backup.GetAllArmorAsync(armorName); }
        }

        public async Task<IEnumerable<string>> GetAllSubclassNamesAsync(string className)
        {
            try { return await _primary.GetAllSubclassNamesAsync(className); }
            catch { return await _backup.GetAllSubclassNamesAsync(className); }
        }

        public async Task<IEnumerable<BackgroundDto>> GetAllBackgroundsAsync()
        {
            try { return await _primary.GetAllBackgroundsAsync(); }
            catch { return await _backup.GetAllBackgroundsAsync(); }
        }

        public async Task<IEnumerable<string>> GetAllSpellcastingClassesAsync()
        {
            try { return await _primary.GetAllSpellcastingClassesAsync(); }
            catch { return await _backup.GetAllSpellcastingClassesAsync(); }
        }

        public async Task<IEnumerable<CantripDto>> GetCantripsByClassAsync(string className)
        {
            try { return await _primary.GetCantripsByClassAsync(className); }
            catch { return await _backup.GetCantripsByClassAsync(className); }
        }
    }
}
