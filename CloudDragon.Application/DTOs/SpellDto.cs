using System.Collections.Generic;

namespace CloudDragon.Application.DTOs
{
    public class SpellDto
    {
        public string Name { get; set; }
        public string School { get; set; }
        public string CastingTime { get; set; }
        public string Range { get; set; }
        public string Duration { get; set; }
        public List<string> Components { get; set; }
        public string Description { get; set; }
    }
}
