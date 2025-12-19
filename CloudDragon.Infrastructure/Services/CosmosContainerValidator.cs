using CloudDragon.Application.Interfaces;
using CloudDragon.Infrastructure.Config;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CloudDragon.Infrastructure.Services
{
    /// <summary>
    /// Validates that required Cosmos DB containers exist for 2014 resources.
    /// </summary>
    public class CosmosContainerValidator
    {
        private readonly ICosmosLoader _loader;
        private readonly CosmosDbOptions _options;
        private readonly ILogger<CosmosContainerValidator> _logger;

        public CosmosContainerValidator(
            ICosmosLoader loader,
            IOptions<CosmosDbOptions> options,
            ILogger<CosmosContainerValidator> logger)
        {
            _loader = loader;
            _options = options.Value;
            _logger = logger;
        }

        /// <summary>
        /// Checks configured containers and logs missing ones.
        /// </summary>
        public async Task ValidateAsync()
        {
            foreach (var containerName in _options.Containers.Keys)
            {
                var exists = await _loader.ContainerExistsAsync(containerName).ConfigureAwait(false);
                if (!exists)
                {
                    _logger.LogWarning("Cosmos container '{Container}' not found. Populate or adjust configuration.", containerName);
                }
                else
                {
                    _logger.LogInformation("Cosmos container '{Container}' is available.", containerName);
                }
            }
        }
    }
}
