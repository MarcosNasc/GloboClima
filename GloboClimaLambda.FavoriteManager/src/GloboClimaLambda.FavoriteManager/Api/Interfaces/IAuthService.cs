using GloboClimaLambda.FavoriteManager.Domain.Entities;

namespace GloboClimaLambda.FavoriteManager.Api.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(User user);
        Task<string?> AuthenticateAsync(string email, string password);
    }
}