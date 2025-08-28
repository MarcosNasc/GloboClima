using System.Net;
using System.Net.Http.Json;
using GloboClimaLambda.FavoriteManager.Api.DTOs.Requests;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Headers;
using System.Text.Json;

namespace GloboClimaLambda.FavoriteManager.IntegrationTests
{
    public class FavoritesControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        public const string Name = "Teste Integração";
        public string Email = $"{Guid.NewGuid().ToString()}@teste-integracao.com";
        public const string Password = "testeIntegração";
        public const string FavoriteType = "clima";
        public const string FavoriteData = "{teste:integração}";

        private readonly HttpClient _client;

        public FavoritesControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Post_CreateFavorite_ReturnsCreated()
        {
            await AuthTestHelpers.RegisterUserAsync(_client, Name, Email, Password);

            var responseHelper = await AuthTestHelpers.AuthenticateAndGetTokenAsync(_client, Email, Password);

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", responseHelper.Token);

            var request = new CreateFavoriteRequest
            {
                UserId = Guid.NewGuid().ToString(),
                FavoriteType = FavoriteType,
                Data = FavoriteData
            };

            // Act
            var response = await _client.PostAsJsonAsync("/favorites", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetFavorite_ReturnsOkAndFavoriteData()
        {
            // Arrange
            await AuthTestHelpers.RegisterUserAsync(_client, Name, Email, Password);

            var responseHelper = await AuthTestHelpers.AuthenticateAndGetTokenAsync(_client, Email, Password);

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", responseHelper.Token);

            var createRequest = new CreateFavoriteRequest
            {
                UserId = Guid.NewGuid().ToString(),
                FavoriteType = FavoriteType,
                Data = FavoriteData
            };

            var createResponse = await _client.PostAsJsonAsync("/favorites", createRequest);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var createContent = await createResponse.Content.ReadAsStringAsync();
            using var createJson = JsonDocument.Parse(createContent);
            var favoriteId = createJson.RootElement
                .GetProperty("data")
                .GetProperty("id")
                .GetString();

            // Act
            var getResponse = await _client.GetAsync($"/favorites/{createRequest.UserId}/{createRequest.FavoriteType}/{favoriteId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var getContent = await getResponse.Content.ReadAsStringAsync();
            using var getJson = JsonDocument.Parse(getContent);

            var data = getJson.RootElement.GetProperty("data");
            Assert.Equal(createRequest.UserId, data.GetProperty("userId").GetString());
            Assert.Equal(FavoriteType, data.GetProperty("favoriteType").GetString());
            Assert.Equal(FavoriteData, data.GetProperty("data").GetString());
        }

        [Fact]
        public async Task GetUserFavorites_ReturnsOkAndFavoritesList()
        {
            // Arrange
            await AuthTestHelpers.RegisterUserAsync(_client, Name, Email, Password);
            var responseHelper = await AuthTestHelpers.AuthenticateAndGetTokenAsync(_client, Email, Password);
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", responseHelper.Token);

            var userId = Guid.NewGuid().ToString();

            var createRequest1 = new CreateFavoriteRequest
            {
                UserId = userId,
                FavoriteType = FavoriteType,
                Data = FavoriteData
            };

            var createResponse = await _client.PostAsJsonAsync("/favorites", createRequest1);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // Act
            var getResponse = await _client.GetAsync($"/favorites/user/{userId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var getContent = await getResponse.Content.ReadAsStringAsync();
            using var getJson = JsonDocument.Parse(getContent);

            var data = getJson.RootElement.GetProperty("data");
            Assert.True(data.ValueKind == JsonValueKind.Array);
            Assert.True(data.GetArrayLength() == 1);

            var foundItem = false;
            foreach (var item in data.EnumerateArray())
            {
                if (item.GetProperty("data").GetString() == FavoriteData)
                    foundItem = true;
            }
            Assert.True(foundItem);
        }

        [Fact]
        public async Task DeleteFavorite_RemovesFavoriteAndReturnsNoContent()
        {
            // Arrange
            await AuthTestHelpers.RegisterUserAsync(_client, Name, Email, Password);
            var responseHelper = await AuthTestHelpers.AuthenticateAndGetTokenAsync(_client, Email, Password);
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", responseHelper.Token);

            var userId = Guid.NewGuid().ToString();

            var createRequest = new CreateFavoriteRequest
            {
                UserId = userId,
                FavoriteType = FavoriteType,
                Data = FavoriteData
            };

            var createResponse = await _client.PostAsJsonAsync("/favorites", createRequest);
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var createContent = await createResponse.Content.ReadAsStringAsync();
            using var createJson = JsonDocument.Parse(createContent);
            var favoriteId = createJson.RootElement
                .GetProperty("data")
                .GetProperty("id")
                .GetString();

            var deleteResponse = await _client.DeleteAsync($"/favorites/{userId}/{FavoriteType}/{favoriteId}");

            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            var getResponse = await _client.GetAsync($"/favorites/{userId}/{FavoriteType}/{favoriteId}");

            Assert.True(getResponse.StatusCode == HttpStatusCode.NotFound);
        }
    }
}