namespace CloudDragon.Infrastructure.Config
{
    public class CosmosDbOptions
    {
        public string EndpointURI { get; set; } = string.Empty;
        public string PrimaryKey { get; set; } = string.Empty;
        public string DatabaseId { get; set; } = "CloudDragon";
        public Dictionary<string, string> Containers { get; set; } = new();
    }
}
