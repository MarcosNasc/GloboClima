using System.Text.Json.Serialization;

namespace GloboClimaLambda.PublicDataApi.Models
{
    public class ClimateInformationApiResponse
    {
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public string Condition { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double WindSpeed { get; set; }
        public int Cloudiness { get; set; }

        public static ClimateInformationApiResponse MapToDto(OpenWeatherMapApiResponse api)
        {
            return new ClimateInformationApiResponse
            {
                City = api.Name ?? "",
                Country = api.Sys?.Country ?? "",
                Temperature = api.Main?.Temp ?? 0,
                FeelsLike = api.Main?.FeelsLike ?? 0,
                Humidity = api.Main?.Humidity ?? 0,
                Condition = api.Weather?.FirstOrDefault()?.Main ?? "",
                Description = api.Weather?.FirstOrDefault()?.Description ?? "",
                WindSpeed = api.Wind?.Speed ?? 0,
                Cloudiness = api.Clouds?.All ?? 0
            };
        }
        
    }

    public class OpenWeatherMapApiResponse
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; } 

        [JsonPropertyName("main")]
        public Main? Main { get; set; } 

        [JsonPropertyName("weather")]
        public List<Weather>? Weather { get; set; } 

        [JsonPropertyName("wind")]
        public Wind? Wind { get; set; } 

        [JsonPropertyName("clouds")]
        public Clouds? Clouds { get; set; } 

        [JsonPropertyName("sys")]
        public Sys? Sys { get; set; } 
    }

    public class Main
    {
        [JsonPropertyName("temp")]
        public double Temp { get; set; }

        [JsonPropertyName("feels_like")]
        public double FeelsLike { get; set; }

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }
    }

    public class Weather
    {
        [JsonPropertyName("main")]
        public string? Main { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    public class Wind
    {
        [JsonPropertyName("speed")]
        public double Speed { get; set; }
    }

    public class Clouds
    {
        [JsonPropertyName("all")]
        public int All { get; set; }
    }

    public class Sys
    {
        [JsonPropertyName("country")]
        public string? Country { get; set; }
    }
}
