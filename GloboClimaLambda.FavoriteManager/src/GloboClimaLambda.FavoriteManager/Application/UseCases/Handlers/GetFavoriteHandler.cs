using System.ComponentModel.DataAnnotations;
using GloboClimaLambda.FavoriteManager.Application.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Queries;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using GloboClimaLambda.FavoriteManager.Domain.Interfaces;

namespace GloboClimaLambda.FavoriteManager.Application.UseCases.Handlers
{
    public class GetFavoriteHandler : IUseCaseHandler<GetFavoriteQuery, Favorite>
    {
        private readonly IFavoriteRepository _repository;

        public GetFavoriteHandler(IFavoriteRepository repository)
        {
            _repository = repository;
        }

        public async Task<Favorite> HandleAsync(GetFavoriteQuery query)
        {
            var favorite = await _repository.GetAsync(query.UserId, query.FavoriteKey);
            return favorite;
        }
    }
}
