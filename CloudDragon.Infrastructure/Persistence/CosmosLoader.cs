using System;
using System.Linq;
using System.Net;
using CloudDragon.Application.Interfaces;
using CloudDragon.Infrastructure.Config;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CloudDragon.Infrastructure.Persistence
{
    /// <summary>
    /// Minimal Cosmos DB access layer for loading 2014 rule resources.
    /// </summary>
    public class CosmosLoader : ICosmosLoader, IAsyncDisposable
    {
        private readonly CosmosClient _client;
        private readonly Database _database;
        private readonly Dictionary<string, Container> _containers;
        private readonly ILogger<CosmosLoader>? _logger;

        public CosmosLoader(IOptions<CosmosDbOptions> options, ILogger<CosmosLoader>? logger = null)
        {
            ArgumentNullException.ThrowIfNull(options);

            var config = options.Value;
            _logger = logger;

            _client = new CosmosClient(config.EndpointURI, config.PrimaryKey);
            _database = _client.GetDatabase(config.DatabaseId);
            _containers = new Dictionary<string, Container>(StringComparer.OrdinalIgnoreCase);

            if (config.Containers is null || config.Containers.Count == 0)
            {
                return;
            }

            foreach (var entry in config.Containers)
            {
                var logicalName = entry.Key;
                var containerName = string.IsNullOrWhiteSpace(entry.Value?.ContainerName)
                    ? entry.Key
                    : entry.Value!.ContainerName!;
                var container = _database.GetContainer(containerName);

                // Register by logical name, and by actual container name if different
                _containers[logicalName] = container;
                if (!string.Equals(logicalName, containerName, StringComparison.OrdinalIgnoreCase))
                {
                    _containers[containerName] = container;
                }
            }
        }

        public async Task UpsertItemAsync(string containerName, object item, string partitionKey)
        {
            if (_containers.TryGetValue(containerName, out var container))
            {
                var response = await container.UpsertItemAsync(item, new PartitionKey(partitionKey));
                if (_logger != null)
                {
                    _logger.LogInformation(
                        "Upserted item into {Container} pk={PartitionKey} (RU {RequestCharge})",
                        containerName, partitionKey, response.RequestCharge);
                }
            }
            else
            {
                _logger?.LogWarning("Cosmos container '{Container}' is not configured; upsert skipped.", containerName);
            }
        }

        public async Task<dynamic?> GetItemByIdAsync(string containerName, string itemId, string partitionKeyValue)
        {
            if (_containers.TryGetValue(containerName, out var container))
            {
                try
                {
                    var response = await container.ReadItemAsync<dynamic>(itemId, new PartitionKey(partitionKeyValue));
                    if (_logger != null)
                    {
                        _logger.LogDebug(
                            "Read item {ItemId} from {Container} pk={PartitionKey} (RU {RequestCharge})",
                            itemId, containerName, partitionKeyValue, response.RequestCharge);
                    }
                    return response.Resource;
                }
                catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    if (_logger != null)
                    {
                        _logger.LogInformation("Item {ItemId} not found in {Container}", itemId, containerName);
                    }
                    return null;
                }
                catch (CosmosException ex)
                {
                    _logger?.LogError(ex, "Error reading item {ItemId} from {Container}", itemId, containerName);
                    throw;
                }
            }

            return null;
        }

        public async Task<List<dynamic>> RunQueryAsync(string containerName, string sqlQuery)
        {
            var results = new List<dynamic>();

            if (_containers.TryGetValue(containerName, out var container))
            {
                var iterator = container.GetItemQueryIterator<dynamic>(sqlQuery);
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    var page = response.Resource.ToList();
                    results.AddRange(page);
                    if (_logger != null)
                    {
                        var count = page.Count;
                        _logger.LogInformation(
                            "Query page from {Container} returned {Count} items (RU {RequestCharge})",
                            containerName,
                            count,
                            response.RequestCharge);
                    }
                }
            }

            return results;
        }

        public async Task<List<dynamic>> RunQueryAsync(string containerName, string sqlQuery, params (string Name, object Value)[] parameters)
        {
            var results = new List<dynamic>();

            if (_containers.TryGetValue(containerName, out var container))
            {
                var queryDef = new QueryDefinition(sqlQuery);
                foreach (var param in parameters)
                {
                    queryDef.WithParameter(param.Name, param.Value);
                }

                var iterator = container.GetItemQueryIterator<dynamic>(queryDef);
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    var page = response.Resource.ToList();
                    results.AddRange(page);
                    if (_logger != null)
                    {
                        var count = page.Count;
                        _logger.LogInformation(
                            "Query page from {Container} returned {Count} items (RU {RequestCharge}) with params {Params}",
                            containerName,
                            count,
                            response.RequestCharge,
                            string.Join(",", parameters.Select(p => p.Name)));
                    }
                }
            }

            return results;
        }

        public async Task DeleteItemAsync(string containerName, string itemId, string partitionKeyValue)
        {
            if (_containers.TryGetValue(containerName, out var container))
            {
                var response = await container.DeleteItemAsync<dynamic>(itemId, new PartitionKey(partitionKeyValue));
                if (_logger != null)
                {
                    _logger.LogInformation(
                        "Deleted item {ItemId} from {Container} pk={PartitionKey} (RU {RequestCharge})",
                        itemId, containerName, partitionKeyValue, (object?)response.RequestCharge);
                }
            }
            else
            {
                _logger?.LogWarning("Cosmos container '{Container}' is not configured; delete skipped.", containerName);
            }
        }

        public async Task<bool> ContainerExistsAsync(string containerName)
        {
            if (!_containers.TryGetValue(containerName, out var container))
            {
                return false;
            }

            try
            {
                await container.ReadContainerAsync().ConfigureAwait(false);
                return true;
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }
            catch (CosmosException ex)
            {
                _logger?.LogError(ex, "Error while checking Cosmos container '{Container}' existence.", containerName);
                return false;
            }
        }

        public ValueTask DisposeAsync()
        {
            _client.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
