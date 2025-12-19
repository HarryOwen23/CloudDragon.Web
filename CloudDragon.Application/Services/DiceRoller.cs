using CloudDragon.Application.Interfaces;

namespace CloudDragon.Application.Services
{
    public class DiceRoller : IDiceRoller
    {
        private readonly Random _random = new();

        public int Roll(int dice, int sides, int dropLowest = 0)
        {
            var rolls = new List<int>(dice);
            for (int i = 0; i < dice; i++)
            {
                rolls.Add(_random.Next(1, sides + 1));
            }

            if (dropLowest > 0)
            {
                rolls = rolls.OrderByDescending(r => r).Skip(dropLowest).ToList();
            }

            return rolls.Sum();
        }
    }
}
