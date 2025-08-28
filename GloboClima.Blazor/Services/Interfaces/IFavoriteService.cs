using GloboClima.Blazor.Models;

namespace GloboClima.Blazor.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<List<FavoriteViewModel>> GetUserFavoritesAsync(string userId, string? favoriteType = null);
        Task<bool> DeleteFavoriteAsync(string userId, string favoriteType, string favoriteId);
    }
}
