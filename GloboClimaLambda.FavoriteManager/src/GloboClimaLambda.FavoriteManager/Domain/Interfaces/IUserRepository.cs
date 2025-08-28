using GloboClimaLambda.FavoriteManager.Domain.Entities;

namespace GloboClimaLambda.FavoriteManager.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetByEmailAsync(string email);

    }
}
