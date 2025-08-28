using System.ComponentModel.DataAnnotations;
using GloboClimaLambda.FavoriteManager.Application.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Queries;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using GloboClimaLambda.FavoriteManager.Domain.Interfaces;

namespace GloboClimaLambda.FavoriteManager.Application.UseCases.Handlers
{
    public class GetUserFavoritesHandler : IUseCaseHandler<GetUserFavoritesQuery, List<Favorite>>
    {
        private readonly IFavoriteRepository _repository;

        public GetUserFavoritesHandler(IFavoriteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Favorite>> HandleAsync(GetUserFavoritesQuery request)
        {
            if (!string.IsNullOrWhiteSpace(request.FavoriteType))
                return await _repository.GetByUserAsync(request.UserId, request.FavoriteType);

            return await _repository.GetByUserAsync(request.UserId);
        }
    }
}
