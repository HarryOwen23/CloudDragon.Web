using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Services;
using Xunit;

namespace CloudDragon.Tests.Services
{
    public class StatBuilderTests
    {
        private sealed class FixedRoller : IDiceRoller
        {
            private readonly int _value;
            public FixedRoller(int value) => _value = value;
            public int Roll(int dice, int sides, int dropLowest = 0) => _value;
        }

        [Fact]
        public void BuildStandardArray_ReturnsExpectedValues()
        {
            var builder = new StatBuilder();

            var stats = builder.BuildStandardArray();

            Assert.Equal(6, stats.Count);
            Assert.Contains(15, stats.Values);
            Assert.Contains(14, stats.Values);
            Assert.Contains(13, stats.Values);
            Assert.Contains(12, stats.Values);
            Assert.Contains(10, stats.Values);
            Assert.Contains(8, stats.Values);
        }

        [Fact]
        public void BuildPointBuy_ClampsBetween8And15()
        {
            var builder = new StatBuilder();
            var baseStats = new Dictionary<string, int>
            {
                ["Strength"] = 20,
                ["Dexterity"] = 7,
                ["Constitution"] = 10,
                ["Intelligence"] = 9,
                ["Wisdom"] = 15,
                ["Charisma"] = 11
            };

            var stats = builder.BuildPointBuy(baseStats);

            Assert.Equal(15, stats["Strength"]);
            Assert.Equal(8, stats["Dexterity"]);
            Assert.Equal(10, stats["Constitution"]);
            Assert.Equal(9, stats["Intelligence"]);
            Assert.Equal(15, stats["Wisdom"]);
            Assert.Equal(11, stats["Charisma"]);
        }

        [Fact]
        public void BuildRolled_UsesDiceRollerValue()
        {
            var builder = new StatBuilder();
            var roller = new FixedRoller(12);

            var stats = builder.BuildRolled(roller);

            Assert.All(stats.Values, v => Assert.Equal(12, v));
        }
    }
}
