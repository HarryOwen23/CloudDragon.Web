namespace CloudDragon.Application.DTOs
{
    public class WeaponDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Damage { get; set; }
        public string? DamageType { get; set; }
        public string? Properties { get; set; }
    }
}
