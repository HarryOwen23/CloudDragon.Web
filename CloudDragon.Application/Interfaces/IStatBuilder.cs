namespace CloudDragon.Application.Interfaces
{
    public interface IStatBuilder
    {
        Dictionary<string, int> BuildStandardArray();
        Dictionary<string, int> BuildPointBuy(Dictionary<string, int> baseStats);
        Dictionary<string, int> BuildRolled(IDiceRoller roller);
    }
}
