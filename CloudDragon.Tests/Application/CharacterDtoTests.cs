using CloudDragon.Application.Constants;
using CloudDragon.Application.DTOs;
using Xunit;

namespace CloudDragon.Tests.Application
{
    public class CharacterDtoTests
    {
        [Fact]
        public void CharacterDto_HasFeaturesCollection()
        {
            var dto = new CharacterDto();
            dto.Features.Add("TestFeature");
            Assert.Contains("TestFeature", dto.Features);
        }

        [Fact]
        public void Clone_CreatesDeepCopyOfCollections()
        {
            var dto = new CharacterDto
            {
                Stats = AbilityScoreKeys.Ordered.ToDictionary(k => k, _ => 10, StringComparer.OrdinalIgnoreCase),
                Abilities = new List<string> { "Keen Sight" },
                Cantrips = new List<CantripDto>
                {
                    new()
                    {
                        Cantrip = "Light",
                        Components = new List<string> { "V" }
                    }
                },
                Modifiers = new Dictionary<string, int> { ["Strength"] = 2 }
            };

            var clone = dto.Clone();

            clone.Stats["Strength"] = 18;
            clone.Abilities.Add("Stealthy");
            clone.Cantrips[0].Components.Add("M");
            clone.Modifiers["Strength"] = 4;

            Assert.Equal(10, dto.Stats["Strength"]);
            Assert.DoesNotContain("Stealthy", dto.Abilities);
            Assert.DoesNotContain("M", dto.Cantrips[0].Components);
            Assert.Equal(2, dto.Modifiers["Strength"]);
        }
    }
}
