using GloboClimaLambda.FavoriteManager.Domain.Entities;

namespace GloboClimaLambda.FavoriteManager.Domain.Interfaces
{
    public interface IFavoriteRepository : IGenericRepository<Favorite>
    {
        Task<List<Favorite>> GetByUserAsync(string userId);

        Task<List<Favorite>> GetByUserAsync(string userId, string favoriteType);

        Task<Favorite?> GetByUserAndFavoriteIdAsync(string userId, string favoriteType, string favoriteId);

    }
}
