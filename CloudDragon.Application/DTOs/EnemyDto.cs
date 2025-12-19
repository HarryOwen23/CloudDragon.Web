namespace CloudDragon.Application.DTOs
{
    public class EnemyDto
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public double ChallengeRating { get; set; }
        public Dictionary<string, int> Stats { get; set; } = new();
        public List<string> Abilities { get; set; } = new();
    }
}
