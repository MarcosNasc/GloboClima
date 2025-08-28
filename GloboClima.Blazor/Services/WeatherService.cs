using GloboClima.Blazor.Services.Interfaces;
using GloboClima.Blazor.Models;
using System.Text.Json;

namespace GloboClima.Blazor.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthService _authService;

        public WeatherService(IHttpClientFactory httpClientFactory, AuthService authService)
        {
            _httpClientFactory = httpClientFactory;
            _authService = authService;
        }

        public async Task<ClimateData?> GetWeatherAsync(string cidade)
        {
            if (string.IsNullOrWhiteSpace(cidade))
                throw new ArgumentException("Cidade não informada.");

            var client = _httpClientFactory.CreateClient("PublicDataApi");

            var responseCoord = await client.GetAsync($"/Weather/coordinates?city={cidade}");
            if (!responseCoord.IsSuccessStatusCode)
                throw new Exception("Cidade não encontrada.");

            var coordJson = await responseCoord.Content.ReadAsStringAsync();
            using var coordDoc = JsonDocument.Parse(coordJson);
            var coordRoot = coordDoc.RootElement;
            var coordData = coordRoot.GetProperty("data");
            var lat = coordData.GetProperty("lat").GetDouble();
            var lon = coordData.GetProperty("lon").GetDouble();

            var responseClima = await client.GetAsync($"/Weather?lat={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}&lon={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
            if (!responseClima.IsSuccessStatusCode)
                throw new Exception("Informações climáticas não encontrada.");

            var climaJson = await responseClima.Content.ReadAsStringAsync();
            using var climaDoc = JsonDocument.Parse(climaJson);
            var climaRoot = climaDoc.RootElement;
            var climaData = climaRoot.GetProperty("data");

            return new ClimateData
            {
                City = climaData.GetProperty("city").GetString(),
                Country = climaData.GetProperty("country").GetString(),
                Temperature = climaData.GetProperty("temperature").GetDouble(),
                FeelsLike = climaData.GetProperty("feelsLike").GetDouble(),
                Humidity = climaData.GetProperty("humidity").GetInt32(),
                Condition = climaData.GetProperty("condition").GetString(),
                Description = climaData.GetProperty("description").GetString(),
                WindSpeed = climaData.GetProperty("windSpeed").GetDouble(),
                Cloudiness = climaData.GetProperty("cloudiness").GetInt32()
            };
        }

        public async Task<bool> SaveFavoriteAsync(ClimateData clima)
        {
            var data = new
            {
                clima.City,
                clima.Country,
                clima.Temperature,
                clima.Condition
            };

            var userId = await _authService.GetUserIdAsync();
            var token = await _authService.GetTokenAsync();
            return await FavoriteService.SaveFavoriteAsync(_httpClientFactory, userId, "clima", data, token);
        }
    }
}
