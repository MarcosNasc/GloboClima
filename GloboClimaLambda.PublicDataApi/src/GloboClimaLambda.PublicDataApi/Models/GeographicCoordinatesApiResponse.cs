using System.Text.Json.Serialization;

namespace GloboClimaLambda.PublicDataApi.Models
{
    public class GeographicCoordinatesApiResponse
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        [JsonPropertyName("lon")]
        public double Lon { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }
        [JsonPropertyName("state")]
        public string? State { get; set; }

    }
}
