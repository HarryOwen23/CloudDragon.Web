namespace CloudDragon.Application.DTOs
{
    public class CharacterSheetDto
    {
        public object? Abilities { get; set; }
        public EquipmentLoadoutDto? Equipment { get; set; }
        public string? UserId { get; set; }
    }
}
