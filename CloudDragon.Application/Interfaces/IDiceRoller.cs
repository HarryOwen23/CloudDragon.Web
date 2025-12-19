namespace CloudDragon.Application.Interfaces
{
    public interface IDiceRoller
    {
        int Roll(int dice, int sides, int dropLowest = 0);
    }
}
