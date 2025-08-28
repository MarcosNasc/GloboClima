using GloboClima.Blazor.Models;

namespace GloboClima.Blazor.Services.Interfaces
{
    public interface IWeatherService
    {
        Task<ClimateData?> GetWeatherAsync(string cidade);
        Task<bool> SaveFavoriteAsync(ClimateData clima);
    }
}
