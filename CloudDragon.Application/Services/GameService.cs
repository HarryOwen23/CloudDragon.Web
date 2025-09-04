using System.Collections.Generic;
using System.Threading.Tasks;
using CloudDragon.Application.DTOs;
using CloudDragon.Application.Services;

namespace CloudDragon.Application.Services
{
    public class GameService
    {
        private readonly EnemyGenerationPlugin _enemyGen;
        private readonly CharacterGenerationPlugin _charGen;
        private readonly CombatCardGeneratorPlugin _combatCardGen;
        private readonly PlayerAbilityGeneratorPlugin _playerAbilityGen;
        private readonly WorldbuildingPlugin _worldbuilding;
        private readonly NPCGenerationPlugin _npcgenerationplugin;


        public GameService(EnemyGenerationPlugin enemyGen, CharacterGenerationPlugin charGen, CombatCardGeneratorPlugin combatCardGen, PlayerAbilityGeneratorPlugin playerAbilityGen)
        {
            _enemyGen = enemyGen;
            _charGen = charGen;
            _combatCardGen = combatCardGen;
            _playerAbilityGen = playerAbilityGen;
        }

        public async Task<List<EnemyDto>> GenerateEnemiesAsync(string prompt, int count = 1, double challengeRating = 1.0, string type = "Standard")
        {
            return await _enemyGen.GenerateEnemiesAsync(prompt, count, challengeRating, type);
        }

        public async Task<List<CharacterDto>> GenerateCharactersAsync(string prompt, int count = 1)
        {
            return await _charGen.GenerateCharacterAsync(prompt, count);
        }

        public async Task<List<CombatCardDto>> GenerateCombatCardsAsync(string type, string context, int count = 5)
        {
            return await _combatCardGen.GenerateCombatCardsAsync(type, context, count);
        }

        public async Task<List<PlayerAbilityDto>> GeneratePlayerAbilitiesAsync(string characterClass, int level, string equipment, int count = 5)
        {
            return await _playerAbilityGen.GeneratePlayerAbilitiesAsync(characterClass, level, equipment, count);
        }

        public async Task<string> UpsertWorldElementAsync(WorldbuildingPlugin.CreationMode mode, string type, string? name, string? summary, string? details, string? tags, string? brief)
        {
            return await _worldbuilding.UpsertElementAsync(mode, type, name, summary, details, tags, brief);
        }
    }
}