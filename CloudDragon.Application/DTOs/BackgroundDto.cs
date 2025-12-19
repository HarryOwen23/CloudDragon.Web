namespace CloudDragon.Application.DTOs
{
    public class BackgroundDto
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
    }
}
