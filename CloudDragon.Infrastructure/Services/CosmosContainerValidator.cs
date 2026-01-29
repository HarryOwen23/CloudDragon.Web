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
            if (_options?.Containers is null || _options.Containers.Count == 0)
            {
                _logger.LogInformation("No Cosmos containers configured; skipping validation.");
                return;
            }

            foreach (var kvp in _options.Containers)
            {
                var logicalName = kvp.Key;
                var configuredName = string.IsNullOrWhiteSpace(kvp.Value?.ContainerName)
                    ? kvp.Key
                    : kvp.Value!.ContainerName!;

                var exists = await _loader.ContainerExistsAsync(logicalName).ConfigureAwait(false)
                    || await _loader.ContainerExistsAsync(configuredName).ConfigureAwait(false);
                if (!exists)
                {
                    _logger.LogWarning("Cosmos container '{Container}' not found. Populate or adjust configuration.", configuredName);
                }
                else
                {
                    _logger.LogInformation("Cosmos container '{Container}' is available.", configuredName);
                }
            }
        }
    }
}
