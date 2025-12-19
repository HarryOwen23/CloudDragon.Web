namespace CloudDragon.Application.DTOs
{
    public class SubclassDto
    {
        public string Name { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public List<SubclassFeatureDto>? Features { get; set; }
    }
}
