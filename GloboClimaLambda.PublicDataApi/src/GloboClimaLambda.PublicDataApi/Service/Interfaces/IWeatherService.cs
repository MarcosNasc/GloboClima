using GloboClimaLambda.PublicDataApi.Models;

namespace GloboClimaLambda.PublicDataApi.Service.Interfaces
{
    public interface IWeatherService
    {
        Task<GeographicCoordinatesApiResponse?> GetCoordinatesAsync(string city);
        Task<ClimateInformationApiResponse?> GetWeatherAsync(double lat,double lon);
    }
}