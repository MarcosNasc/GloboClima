using GloboClimaLambda.PublicDataApi.Models;
using GloboClimaLambda.PublicDataApi.Options;
using GloboClimaLambda.PublicDataApi.Service.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;

namespace GloboClimaLambda.PublicDataApi.Service
{
    public class CountryService : ICountryService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly IMemoryCache _cache;
        private readonly ILogger<CountryService> _logger;

        public CountryService(
            HttpClient httpClient,
            IOptions<RestCountriesOption> options,
            IMemoryCache cache, 
            ILogger<CountryService> logger)
        {
            _httpClient = httpClient;
            _baseUrl = options.Value.BaseUrl;
            _cache = cache;
            _logger = logger;
        }

        public async Task<DemographicinformationApiResponse?> GetCountryByNameAsync(string name)
        {
            var cacheKey = $"country_{name.ToLower()}";
            if (_cache.TryGetValue(cacheKey, out DemographicinformationApiResponse? cached))
            {
                _logger.LogInformation($"{name} retornado do cache", cacheKey);
                return cached;
            }

            try
            {
                var url = $"{_baseUrl}/name/{name}";
                var response = await _httpClient.GetAsync(url);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    _logger.LogWarning("Erro ao buscar país {Name}: {StatusCode}", name, response.StatusCode);
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                var countries = JsonSerializer.Deserialize<List<RestCountriesApiResponse>>(json);
                var country = countries?.FirstOrDefault();
                if (country == null)
                    return null;

                var dto = DemographicinformationApiResponse.MapToDto(country);
                _cache.Set(cacheKey, dto, TimeSpan.FromMinutes(10));
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exceção ao buscar país {Name}", name);
                return null;
            }
        }
    }
}
