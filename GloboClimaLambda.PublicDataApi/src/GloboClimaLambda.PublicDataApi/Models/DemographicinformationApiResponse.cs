using System.Text.Json.Serialization;

namespace GloboClimaLambda.PublicDataApi.Models
{
    public class DemographicinformationApiResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Capital { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public long Population { get; set; }
        public List<string> Languages { get; set; } = new();
        public List<string> Currencies { get; set; } = new();
        public double Area { get; set; }
        public string Continent { get; set; } = string.Empty;

        public static DemographicinformationApiResponse MapToDto(RestCountriesApiResponse api)
        {
            return new DemographicinformationApiResponse
            {
                Name = api.Name?.Common ?? "",
                Capital = api.Capital?.FirstOrDefault() ?? "",
                Region = api.Region ?? "",
                Population = api.Population,
                Languages = api.Languages != null ? new List<string>(api.Languages.Values) : new List<string>(),
                Currencies = api.Currencies != null ? new List<string>(api.Currencies.Values.Select(c => c.Name ?? "")) : new List<string>(),
                Area = api.Area,
                Continent = api.Continents?.FirstOrDefault() ?? ""
            };
        }
    }

    public class RestCountriesApiResponse
    {
        [JsonPropertyName("name")]
        public CountryName? Name { get; set; }

        [JsonPropertyName("capital")]
        public List<string>? Capital { get; set; }

        [JsonPropertyName("region")]
        public string? Region { get; set; }

        [JsonPropertyName("population")]
        public long Population { get; set; }

        [JsonPropertyName("languages")]
        public Dictionary<string, string>? Languages { get; set; }

        [JsonPropertyName("currencies")]
        public Dictionary<string, Currency>? Currencies { get; set; }

        [JsonPropertyName("area")]
        public double Area { get; set; }

        [JsonPropertyName("continents")]
        public List<string>? Continents { get; set; }
    }

    public class CountryName
    {
        [JsonPropertyName("common")]
        public string? Common { get; set; }
    }

    public class NativeName
    {
        [JsonPropertyName("official")]
        public string? Official { get; set; }

        [JsonPropertyName("common")]
        public string? Common { get; set; }
    }


    public class Currency
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }
    }

   
}
