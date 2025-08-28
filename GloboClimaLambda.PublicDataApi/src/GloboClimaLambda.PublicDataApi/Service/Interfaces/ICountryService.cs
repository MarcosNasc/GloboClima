using GloboClimaLambda.PublicDataApi.Models;

namespace GloboClimaLambda.PublicDataApi.Service.Interfaces
{
    public interface ICountryService
    {
        Task<DemographicinformationApiResponse?> GetCountryByNameAsync(string name);
    }
}