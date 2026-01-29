using System;
using CloudDragon.Application.Interfaces;
using CloudDragon.Infrastructure.Config;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace CloudDragon.Infrastructure.Persistence
{
    /// <summary>
    /// Minimal Cosmos DB access layer for loading 2014 rule resources.
    /// </summary>
    public class Cosmos_Loader : ICosmosLoader
    {
        private readonly CosmosClient _client;
        private readonly Database _database;
        private readonly Dictionary<string, Container> _containers;

        public Cosmos_Loader(IOptions<CosmosDbOptions> options)
        {
            var config = options.Value;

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
                await container.UpsertItemAsync(item, new PartitionKey(partitionKey));
            }
        }

        public async Task<dynamic?> GetItemByIdAsync(string containerName, string itemId, string partitionKeyValue)
        {
            if (_containers.TryGetValue(containerName, out var container))
            {
                try
                {
                    var response = await container.ReadItemAsync<dynamic>(itemId, new PartitionKey(partitionKeyValue));
                    return response.Resource;
                }
                catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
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
                    results.AddRange(response.Resource);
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
                    results.AddRange(response.Resource);
                }
            }

            return results;
        }

        public async Task DeleteItemAsync(string containerName, string itemId, string partitionKeyValue)
        {
            if (_containers.TryGetValue(containerName, out var container))
            {
                await container.DeleteItemAsync<dynamic>(itemId, new PartitionKey(partitionKeyValue));
            }
        }

        public Task<bool> ContainerExistsAsync(string containerName)
        {
            return Task.FromResult(_containers.ContainsKey(containerName));
        }
    }
}
