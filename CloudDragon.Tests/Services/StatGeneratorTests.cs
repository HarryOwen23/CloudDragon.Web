using CloudDragon.Application.Services.StatGenerator;
using Xunit;

namespace CloudDragon.Tests.Services
{
    public class StatGeneratorTests
    {
        [Fact]
        public void StandardArray_AssignsStandardValuesInOrder()
        {
            var generator = new StandardArrayStatGenerator();
            var preferences = new Dictionary<string, int>
            {
                ["Strength"] = 0,
                ["Dexterity"] = 0,
                ["Constitution"] = 0,
                ["Intelligence"] = 0,
                ["Wisdom"] = 0,
                ["Charisma"] = 0
            };

            var stats = generator.GenerateStats(preferences, race: null);

            Assert.Equal(6, stats.Count);
            Assert.Equal(15, stats["Strength"]);
            Assert.Equal(14, stats["Dexterity"]);
            Assert.Equal(13, stats["Constitution"]);
            Assert.Equal(12, stats["Intelligence"]);
            Assert.Equal(10, stats["Wisdom"]);
            Assert.Equal(8, stats["Charisma"]);
        }

        [Fact]
        public void PointBuy_ClampsWithinRange()
        {
            var generator = new PointBuyStatGenerator();
            var proposed = new Dictionary<string, int>
            {
                ["Strength"] = 5,
                ["Dexterity"] = 18,
                ["Constitution"] = 12,
                ["Intelligence"] = 10,
                ["Wisdom"] = 9,
                ["Charisma"] = 15
            };

            var stats = generator.GenerateStats(proposed, race: null);

            Assert.Equal(8, stats["Strength"]);
            Assert.Equal(15, stats["Dexterity"]);
            Assert.Equal(12, stats["Constitution"]);
            Assert.Equal(10, stats["Intelligence"]);
            Assert.Equal(9, stats["Wisdom"]);
            Assert.Equal(15, stats["Charisma"]);
        }

        [Fact]
        public void DiceRoll_GeneratesSixScoresInRange()
        {
            var generator = new DiceRollStatGenerator();
            var stats = generator.GenerateStats(race: null);

            Assert.Equal(6, stats.Count);
            Assert.All(stats.Values, v => Assert.InRange(v, 3, 20)); // 4d6 drop lowest + possible race bonus
        }
    }
}
