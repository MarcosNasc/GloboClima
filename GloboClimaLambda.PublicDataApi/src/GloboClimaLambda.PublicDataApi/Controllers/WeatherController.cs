using GloboClimaLambda.PublicDataApi.Models;
using GloboClimaLambda.PublicDataApi.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GloboClimaLambda.PublicDataApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly ILogger<WeatherController> _logger;
        private readonly IWeatherService _weatherService;

        public WeatherController(ILogger<WeatherController> logger, IWeatherService weatherService)
        {
            _logger = logger;
            _weatherService = weatherService;
        }

        [HttpGet("coordinates")]
        public async Task<IActionResult> GetCoordinates(string city)
        {
            _logger.LogInformation("Recebida requisição para buscar coordenadas da cidade: {City}", city);

            var result = await _weatherService.GetCoordinatesAsync(city);

            if (result == null)
            {
                _logger.LogWarning("Coordenadas não encontradas para a cidade: {City}", city);
                return NotFound(Result<GeographicCoordinatesApiResponse>.Fail("Localização não encontrada para os parâmetros informados."));
            }

            _logger.LogInformation("Coordenadas encontradas para a cidade: {City} (Lat: {Lat}, Lon: {Lon})", result.Name, result.Lat, result.Lon);
            return Ok(Result<GeographicCoordinatesApiResponse>.Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetWeather(double lat, double lon)
        {
            _logger.LogInformation("Recebida requisição para buscar clima nas coordenadas: Lat {Lat}, Lon {Lon}", lat, lon);

            var result = await _weatherService.GetWeatherAsync(lat, lon);

            if (result == null)
            {
                _logger.LogWarning("Clima não encontrado para as coordenadas: Lat {Lat}, Lon {Lon}", lat, lon);
                return NotFound(Result<ClimateInformationApiResponse>.Fail("Clima não encontrado para as coordenadas informadas."));
            }

            _logger.LogInformation("Clima encontrado para {City}, {Country}: {Temperature}°C, {Condition}", result.City, result.Country, result.Temperature, result.Condition);
            return Ok(Result<ClimateInformationApiResponse>.Ok(result));
        }
    }
}
