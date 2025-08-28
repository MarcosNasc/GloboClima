using GloboClimaLambda.PublicDataApi.Models;
using GloboClimaLambda.PublicDataApi.Options;
using GloboClimaLambda.PublicDataApi.Service.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using System.Xml.Linq;

namespace GloboClimaLambda.PublicDataApi.Service
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl;
        private readonly IMemoryCache _cache;
        private readonly ILogger<WeatherService> _logger;

        public WeatherService(
            HttpClient httpClient,
            IOptions<OpenWeatherMapOption> options,
            IMemoryCache cache,
            ILogger<WeatherService> logger)
        {
            _httpClient = httpClient;
            _apiKey = options.Value.ApiKey;
            _baseUrl = options.Value.BaseUrl;
            _cache = cache;
            _logger = logger;
        }

        public async Task<GeographicCoordinatesApiResponse?> GetCoordinatesAsync(string city)
        {
            var cacheKey = $"coords_{city.ToLower()}";
            if (_cache.TryGetValue(cacheKey, out GeographicCoordinatesApiResponse? cached))
            {
                _logger.LogInformation($"{city} retornado do cache", cacheKey);
                return cached;
            }

            try
            {
                var url = $"{_baseUrl}/geo/1.0/direct?q={city}&limit=1&appid={_apiKey}&lang=pt_br";
                var response = await _httpClient.GetAsync(url);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    _logger.LogWarning("Erro ao buscar coordenadas para {City}: {StatusCode}", city, response.StatusCode);
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<List<GeographicCoordinatesApiResponse>>(json);
                var coord = result?.FirstOrDefault();
                if (coord != null)
                    _cache.Set(cacheKey, coord, TimeSpan.FromMinutes(10));
                return coord;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exceção ao buscar coordenadas para {City}", city);
                return null;
            }
        }

        public async Task<ClimateInformationApiResponse?> GetWeatherAsync(double lat, double lon)
        {
            var cacheKey = $"weather_{lat}_{lon}";
            if (_cache.TryGetValue(cacheKey, out ClimateInformationApiResponse? cached))
            {
                _logger.LogInformation($"{lat}x{lon} retornado do cache", cacheKey);
                return cached;
            }

            try
            {
                var url = $"{_baseUrl}/data/2.5/weather?lat={lat}&lon={lon}&appid={_apiKey}&units=metric&lang=pt_br";
                var response = await _httpClient.GetAsync(url);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    _logger.LogWarning("Erro ao buscar clima para {Lat},{Lon}: {StatusCode}", lat, lon, response.StatusCode);
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<OpenWeatherMapApiResponse>(json);
                if (apiResponse == null)
                    return null;

                var clima = ClimateInformationApiResponse.MapToDto(apiResponse);
                _cache.Set(cacheKey, clima, TimeSpan.FromMinutes(10));
                return clima;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exceção ao buscar clima para {Lat},{Lon}", lat, lon);
                return null;
            }
        }
    }
}
