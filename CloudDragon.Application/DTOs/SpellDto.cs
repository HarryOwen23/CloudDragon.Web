using System.Collections.Generic;

namespace CloudDragon.Application.DTOs
{
    public class SpellDto
    {
        public string Name { get; set; } = string.Empty;
        public string School { get; set; } = string.Empty;
        public string CastingTime { get; set; } = string.Empty;
        public string Range { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public List<string> Components { get; set; } = new();
        public string Description { get; set; } = string.Empty;
    }
}
