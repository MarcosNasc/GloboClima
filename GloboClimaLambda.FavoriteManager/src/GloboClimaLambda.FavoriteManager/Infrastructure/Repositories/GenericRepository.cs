using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;

public class GenericRepository<T> where T : class 
{
    protected readonly IDynamoDBContext _context;

    public GenericRepository(IAmazonDynamoDB dynamoDb)
    {
        _context = new DynamoDBContext(dynamoDb);
    }

    public async Task SaveAsync(T entity)
    {
        await _context.SaveAsync(entity);
    }

    public async Task<T?> GetAsync(object partitionKey, object? sortKey = null)
    {
        if (sortKey is not null)
            return await _context.LoadAsync<T>(partitionKey, sortKey);
        else
            return await _context.LoadAsync<T>(partitionKey);
    }

    public async Task DeleteAsync(object partitionKey, object? sortKey = null)
    {
        if (sortKey is not null)
            await _context.DeleteAsync<T>(partitionKey, sortKey);
        else
            await _context.DeleteAsync<T>(partitionKey);
    }
}