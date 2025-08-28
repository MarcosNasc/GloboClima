using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using GloboClimaLambda.FavoriteManager.Domain.Interfaces;

public class FavoriteRepository : GenericRepository<Favorite>, IFavoriteRepository
{
    public FavoriteRepository(IAmazonDynamoDB dynamoDb) : base(dynamoDb)
    {
    }

    public async Task<List<Favorite>> GetByUserAsync(string userId)
    {
        var query = _context.QueryAsync<Favorite>(userId);
        return await query.GetRemainingAsync();
    }

    public async Task<List<Favorite>> GetByUserAsync(string userId, string favoriteType)
    {
        var query = _context.QueryAsync<Favorite>(
            userId,
            QueryOperator.BeginsWith,
            [$"{favoriteType}#"]
        );
        return await query.GetRemainingAsync();
    }

    public async Task<Favorite?> GetByUserAndFavoriteIdAsync(string userId, string favoriteType, string favoriteId)
    {
        var favoriteKey = $"{favoriteType}#{favoriteId}";
        return await GetAsync(userId, favoriteKey);
    }
}