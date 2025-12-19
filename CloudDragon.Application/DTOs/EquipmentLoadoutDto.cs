namespace CloudDragon.Application.DTOs
{
    public class EquipmentLoadoutDto
    {
        public string? PrimaryWeapon { get; set; }
        public string? OffHand { get; set; }
        public string? Armor { get; set; }
        public List<string> Accessories { get; set; } = new();
        public List<string> Weapons { get; set; } = new();
        public List<string> Items { get; set; } = new();
    }
}
