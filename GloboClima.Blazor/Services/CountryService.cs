using GloboClima.Blazor.Services.Interfaces;
using GloboClima.Blazor.Models;
using System.Net;
using System.Text.Json;

namespace GloboClima.Blazor.Services
{
    public class CountryService : ICountryService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthService _authService;

        public CountryService(IHttpClientFactory httpClientFactory, AuthService authService)
        {
            _httpClientFactory = httpClientFactory;
            _authService = authService;
        }

        public async Task<DemographicinformationDatal?> GetCountryAsync(string nomePais)
        {
            if (string.IsNullOrWhiteSpace(nomePais))
                throw new ArgumentException("Informe o nome do país.");

            var client = _httpClientFactory.CreateClient("PublicDataApi");
            var response = await client.GetAsync($"/Country/{Uri.EscapeDataString(nomePais)}");

            if (response.StatusCode != HttpStatusCode.OK)
                throw new Exception("País não encontrado.");

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var data = root.GetProperty("data");

            return new DemographicinformationDatal
            {
                Name = data.GetProperty("name").GetString(),
                Capital = data.GetProperty("capital").GetString(),
                Region = data.GetProperty("region").GetString(),
                Population = data.GetProperty("population").GetInt64(),
                Languages = data.TryGetProperty("languages", out var langs) && langs.ValueKind == JsonValueKind.Array
                    ? langs.EnumerateArray().Select(x => x.GetString() ?? "").ToList()
                    : new List<string>(),
                Currencies = data.TryGetProperty("currencies", out var currs) && currs.ValueKind == JsonValueKind.Array
                    ? currs.EnumerateArray().Select(x => x.GetString() ?? "").ToList()
                    : new List<string>(),
                Area = data.GetProperty("area").GetDouble(),
                Continent = data.GetProperty("continent").GetString()
            };
        }

        public async Task<bool> SaveFavoriteAsync(DemographicinformationDatal pais)
        {
            var data = new
            {
                pais.Name,
                pais.Capital,
                pais.Region,
                pais.Population,
                pais.Languages,
                pais.Currencies,
                pais.Area,
                pais.Continent
            };

            var userId = await _authService.GetUserIdAsync();
            var token = await _authService.GetTokenAsync();
            return await FavoriteService.SaveFavoriteAsync(_httpClientFactory, userId, "pais", data, token);
        }
    }
}
