using GloboClimaLambda.PublicDataApi.Models;
using GloboClimaLambda.PublicDataApi.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GloboClimaLambda.PublicDataApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        private readonly ILogger<CountryController> _logger;

        public CountryController(ICountryService countryService, ILogger<CountryController> logger)
        {
            _countryService = countryService;
            _logger = logger;
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetCountry(string name)
        {
            _logger.LogInformation("Recebida requisição para buscar país: {CountryName}", name);

            var result = await _countryService.GetCountryByNameAsync(name);

            if (result == null)
            {
                _logger.LogWarning("País não encontrado: {CountryName}", name);
                return NotFound(Result<DemographicinformationApiResponse>.Fail("País não encontrado."));
            }

            _logger.LogInformation("País encontrado: {CountryName}", result.Name);
            return Ok(Result<DemographicinformationApiResponse>.Ok(result));
        }
    }
}
