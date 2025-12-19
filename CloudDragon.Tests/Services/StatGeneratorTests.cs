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
                ["STR"] = 0,
                ["DEX"] = 0,
                ["CON"] = 0,
                ["INT"] = 0,
                ["WIS"] = 0,
                ["CHA"] = 0
            };

            var stats = generator.GenerateStats(preferences, race: null);

            Assert.Equal(6, stats.Count);
            Assert.Equal(15, stats["STR"]);
            Assert.Equal(14, stats["DEX"]);
            Assert.Equal(13, stats["CON"]);
            Assert.Equal(12, stats["INT"]);
            Assert.Equal(10, stats["WIS"]);
            Assert.Equal(8, stats["CHA"]);
        }

        [Fact]
        public void PointBuy_ClampsWithinRange()
        {
            var generator = new PointBuyStatGenerator();
            var proposed = new Dictionary<string, int>
            {
                ["STR"] = 5,
                ["DEX"] = 18,
                ["CON"] = 12,
                ["INT"] = 10,
                ["WIS"] = 9,
                ["CHA"] = 15
            };

            var stats = generator.GenerateStats(proposed, race: null);

            Assert.Equal(8, stats["STR"]);
            Assert.Equal(15, stats["DEX"]);
            Assert.Equal(12, stats["CON"]);
            Assert.Equal(10, stats["INT"]);
            Assert.Equal(9, stats["WIS"]);
            Assert.Equal(15, stats["CHA"]);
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
