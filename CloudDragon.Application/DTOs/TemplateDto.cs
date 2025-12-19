namespace CloudDragon.Application.DTOs
{
    /// <summary>
    /// Client-side template persisted in local storage for CharacterGenerator.
    /// </summary>
    public class TemplateDto
    {
        public string? Prompt { get; set; }
        public int Count { get; set; }
        public int? Level { get; set; }
        public string? Race { get; set; }
        public string? ClassBias { get; set; }
        public string? Alignment { get; set; }
        public string? Tone { get; set; }
        public string? Genre { get; set; }
        public string? MustInclude { get; set; }
        public string? Avoid { get; set; }
        public string? Setting { get; set; }
        public string? SelectedBackgroundId { get; set; }
        public string? SelectedSubclass { get; set; }
        public string? SelectedArmor { get; set; }
        public string? SelectedWeapon { get; set; }
    }
}
