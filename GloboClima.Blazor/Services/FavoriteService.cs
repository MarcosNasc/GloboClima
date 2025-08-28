using GloboClima.Blazor.Services.Interfaces;
using GloboClima.Blazor.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace GloboClima.Blazor.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthService _authService;

        public FavoriteService(IHttpClientFactory httpClientFactory, AuthService authService)
        {
            _httpClientFactory = httpClientFactory;
            _authService = authService;
        }

        public static async Task<bool> SaveFavoriteAsync(
            IHttpClientFactory httpClientFactory,
            string userId,
            string favoriteType,
            object data,
            string? jwtToken = null)
        {
            var client = httpClientFactory.CreateClient("FavoriteManagerApi");

            if (!string.IsNullOrWhiteSpace(jwtToken))
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken);

            var dataJson = JsonSerializer.Serialize(data);

            var payload = new
            {
                UserId = userId,
                FavoriteType = favoriteType,
                Data = dataJson
            };

            var response = await client.PostAsJsonAsync("/Favorites", payload);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<FavoriteViewModel>> GetUserFavoritesAsync(string userId, string? favoriteType = null)
        {
            var client = _httpClientFactory.CreateClient("FavoriteManagerApi");
            var url = $"/Favorites/user/{userId}";
            if (!string.IsNullOrWhiteSpace(favoriteType))
                url += $"?favoriteType={favoriteType}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Erro ao buscar favoritos: {response.StatusCode}",
                    null,
                    response.StatusCode
                );
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var data = doc.RootElement.GetProperty("data");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<List<FavoriteViewModel>>(data.GetRawText(), options) ?? new List<FavoriteViewModel>();
            Console.WriteLine(data.GetRawText());
            return result;
        }

        public async Task<bool> DeleteFavoriteAsync(string userId, string favoriteType, string favoriteId)
        {
            var client = _httpClientFactory.CreateClient("FavoriteManagerApi");
            var url = $"/Favorites/{userId}/{favoriteType}/{favoriteId}";
            var response = await client.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Erro ao deletar favorito: {response.StatusCode}",
                    null,
                    response.StatusCode
                );
            }

            return true;
        }
    }
}