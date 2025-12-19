namespace CloudDragon.Application.Interfaces
{
    public interface ICosmosLoader
    {
        Task UpsertItemAsync(string containerName, object item, string partitionKey);
        Task<dynamic?> GetItemByIdAsync(string containerName, string itemId, string partitionKeyValue);
        Task<List<dynamic>> RunQueryAsync(string containerName, string sqlQuery);
        Task<List<dynamic>> RunQueryAsync(string containerName, string sqlQuery, params (string Name, object Value)[] parameters);
        Task DeleteItemAsync(string containerName, string itemId, string partitionKeyValue);
        Task<bool> ContainerExistsAsync(string containerName);
    }
}
