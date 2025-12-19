namespace CloudDragon.Application.DTOs
{
    public class CantripDto
    {
        public string Cantrip { get; set; } = string.Empty;
        public string? School { get; set; }
        public string? Description { get; set; }
        public string? CastingTime { get; set; }
        public string? Range { get; set; }
        public string? Duration { get; set; }
        public List<string> Components { get; set; } = new();
        public string? Material { get; set; }
    }
}
