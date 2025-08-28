using GloboClimaLambda.FavoriteManager.Application.UseCases.Handlers;
using GloboClimaLambda.FavoriteManager.Domain.Interfaces;
using Moq;

namespace GloboClimaLambda.FavoriteManager.Tests
{
    public partial class UseCaseHandlerTests
    {
        private Mock<IFavoriteRepository> GetRepository()
        {
            return new Mock<IFavoriteRepository>();
        }

        private CreateFavoriteHandler GetCreateFavoriteHandler(Mock<IFavoriteRepository>? repoMock = null)
        {
            return new CreateFavoriteHandler((repoMock ?? GetRepository()).Object);
        }

        private GetFavoriteHandler GetFavoriteHandler(Mock<IFavoriteRepository>? repoMock = null)
        {
            return new GetFavoriteHandler((repoMock ?? GetRepository()).Object);
        }

        private GetUserFavoritesHandler GetUserFavoritesHandler(Mock<IFavoriteRepository>? repoMock = null)
        {
            return new GetUserFavoritesHandler((repoMock ?? GetRepository()).Object);
        }

        private DeleteFavoriteHandler GetDeleteFavoriteHandler(Mock<IFavoriteRepository>? repoMock = null)
        {
            return new DeleteFavoriteHandler((repoMock ?? GetRepository()).Object);
        }
    }
}