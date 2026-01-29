using System;

namespace CloudDragon.Infrastructure.Config
{
    public class CosmosDbOptions
    {
        public string EndpointURI { get; set; } = string.Empty;
        public string PrimaryKey { get; set; } = string.Empty;
        public string DatabaseId { get; set; } = "CloudDragon";
        public Dictionary<string, CosmosContainerOptions> Containers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public class CosmosContainerOptions
    {
        /// <summary>
        /// Optional explicit container name; if empty the dictionary key is used.
        /// </summary>
        public string? ContainerName { get; set; }
        public string? PartitionKey { get; set; }
        public Dictionary<string, string> ItemIds { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }
}
