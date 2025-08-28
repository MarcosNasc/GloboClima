using GloboClima.Blazor.Models;

namespace GloboClima.Blazor.Services.Interfaces
{
    public interface ICountryService
    {
        Task<DemographicinformationDatal?> GetCountryAsync(string nomePais);
        Task<bool> SaveFavoriteAsync(DemographicinformationDatal pais);
    }
}
