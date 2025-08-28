using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.DataModel;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using GloboClimaLambda.FavoriteManager.Domain.Interfaces;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(IAmazonDynamoDB dynamoDb) : base(dynamoDb)
    {
    }
    public async Task<User?> GetByEmailAsync(string email)
    {
        var emailIndexName = "Email-index"; 
        var queryConfig = new DynamoDBOperationConfig
        {
            IndexName = emailIndexName
        };

        var results = await _context.QueryAsync<User>(email, queryConfig).GetNextSetAsync();
        return results.FirstOrDefault();
    }
}