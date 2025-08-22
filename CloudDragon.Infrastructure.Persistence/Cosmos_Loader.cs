using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CloudDragon.Application.Interfaces;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

namespace CloudDragon.Infrastructure.Persistence
{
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
            _containers = new Dictionary<string, Container>();

            foreach (var entry in config.Containers)
            {
                _containers[entry.Key] = _database.GetContainer(entry.Key);
            }
        }

        public async Task UpsertItemAsync(string containerName, object item, string partitionKey)
        {
            if (_containers.TryGetValue(containerName, out var container))
            {
                await container.UpsertItemAsync(item, new PartitionKey(partitionKey));
            }
            else
            {
                Console.WriteLine($"Container '{containerName}' not found.");
            }
        }

        public async Task<dynamic> GetItemByIdAsync(string containerName, string itemId, string partitionKeyValue)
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
                    Console.WriteLine($"Item '{itemId}' not found in '{containerName}'.");
                }
                catch (CosmosException ex)
                {
                    Console.WriteLine($"Cosmos DB error: {ex.Message}");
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

        public async Task DeleteItemAsync(string containerName, string itemId, string partitionKeyValue)
        {
            if (_containers.TryGetValue(containerName, out var container))
            {
                await container.DeleteItemAsync<dynamic>(itemId, new PartitionKey(partitionKeyValue));
            }
            else
            {
                Console.WriteLine($"Container '{containerName}' not found.");
            }
        }

        public async Task<bool> ContainerExistsAsync(string containerName)
        {
            return _containers.ContainsKey(containerName);
        }
    }
}