using System.ComponentModel.DataAnnotations;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Commands;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Queries;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using Moq;

namespace GloboClimaLambda.FavoriteManager.Tests
{
    public partial class UseCaseHandlerTests
    {
        [Fact]
        public async Task CreateFavoriteHandler_HandleAsync_Success()
        {
            // Arrange
            var repoMock = GetRepository();
            var handler = GetCreateFavoriteHandler(repoMock);

            var command = new CreateFavoriteCommand
            {
                UserId = Guid.NewGuid().ToString(),
                FavoriteType = "clima",
                Data = "dados"
            };

            // Act
            var result = await handler.HandleAsync(command);

            // Assert
            repoMock.Verify(r => r.SaveAsync(It.Is<Favorite>(f =>
                f.UserId == command.UserId &&
                f.FavoriteType == command.FavoriteType &&
                f.Data == command.Data
            )), Times.Once);

            Assert.NotNull(result);
            Assert.Equal(command.UserId, result.UserId);
            Assert.Equal(command.FavoriteType, result.FavoriteType);
            Assert.Equal(command.Data, result.Data);
        }

        [Fact]
        public async Task CreateFavoriteHandler_HandleAsync_Error_ValidationException()
        {
            // Arrange
            var repoMock = GetRepository();
            var handler = GetCreateFavoriteHandler(repoMock);

            var command = new CreateFavoriteCommand
            {
                UserId = "", 
                FavoriteType = "",
                Data = "" 
            };

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => handler.HandleAsync(command));
            repoMock.Verify(r => r.SaveAsync(It.IsAny<Favorite>()), Times.Never);
        }

        [Fact]
        public async Task GetFavoriteHandler_HandleAsync_Success()
        {
            // Arrange
            var repoMock = GetRepository();
            var handler = GetFavoriteHandler(repoMock);

            var userId = "user1";
            var favoriteType = "clima";
            var favoriteId = "123";
            var favoriteKey = $"{favoriteType}#{favoriteId}";

            var expectedFavorite = new Favorite(userId, favoriteType, "dados");
            

            repoMock.Setup(r => r.GetAsync(userId, favoriteKey))
                .ReturnsAsync(expectedFavorite);

            var query = new GetFavoriteQuery
            {
                UserId = userId,
                FavoriteKey = favoriteKey
            };

            // Act
            var result = await handler.HandleAsync(query);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedFavorite.UserId, result.UserId);
            Assert.Equal(expectedFavorite.FavoriteType, result.FavoriteType);
            Assert.Equal(expectedFavorite.Id, result.Id);
            Assert.Equal(expectedFavorite.FavoriteKey, result.FavoriteKey);
            Assert.Equal(expectedFavorite.Data, result.Data);
            repoMock.Verify(r => r.GetAsync(userId, favoriteKey), Times.Once);
        }

        

        [Fact]
        public async Task GetUserFavoritesHandler_HandleAsync_Success()
        {
            // Arrange
            var repoMock = GetRepository();
            var handler = GetUserFavoritesHandler(repoMock);

            var userId = Guid.NewGuid().ToString();
            var favoriteType = "clima";
            var expectedFavorites = new List<Favorite>
            {
                new Favorite(userId, favoriteType, "dados1"),
                new Favorite(userId, favoriteType, "dados2")
            };

            repoMock.Setup(r => r.GetByUserAsync(userId, favoriteType))
                .ReturnsAsync(expectedFavorites);

            var query = new GetUserFavoritesQuery
            {
                UserId = userId,
                FavoriteType = favoriteType
            };

            // Act
            var result = await handler.HandleAsync(query);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.All(result, f => Assert.Equal(userId, f.UserId));
            repoMock.Verify(r => r.GetByUserAsync(userId, favoriteType), Times.Once);
        }

        [Fact]
        public async Task DeleteFavoriteHandler_HandleAsync_Success()
        {
            // Arrange
            var repoMock = GetRepository();
            var handler = GetDeleteFavoriteHandler(repoMock);

            var userId = "user1";
            var favoriteType = "clima";
            var favoriteId = "123";
            var favoriteKey = $"{favoriteType}#{favoriteId}";

            var command = new DeleteFavoriteCommand
            {
                UserId = userId,
                FavoriteKey = favoriteKey
            };

            repoMock.Setup(r => r.DeleteAsync(userId, favoriteKey))
                .Returns(Task.CompletedTask);

            // Act
            await handler.HandleAsync(command);

            // Assert
            repoMock.Verify(r => r.DeleteAsync(userId, favoriteKey), Times.Once);
        }

        [Fact]
        public async Task DeleteFavoriteHandler_HandleAsync_Error_ValidationException()
        {
            // Arrange
            var repoMock = GetRepository();
            var handler = GetDeleteFavoriteHandler(repoMock);

            var command = new DeleteFavoriteCommand
            {
                UserId = "", // Inválido
                FavoriteKey = "" // Inválido
            };

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => handler.HandleAsync(command));
            repoMock.Verify(r => r.DeleteAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }
    }
}