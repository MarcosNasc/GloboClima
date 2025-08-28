using GloboClimaLambda.PublicDataApi.Options;
using GloboClimaLambda.PublicDataApi.Service;
using GloboClimaLambda.PublicDataApi.Service.Interfaces;
using Microsoft.OpenApi.Models;

namespace GloboClimaLambda.PublicDataApi
{
    public static class ApplicationConfig
    {
        public static IServiceCollection AddOptions(this IServiceCollection services , IConfiguration configuration)
        {
            services.Configure<OpenWeatherMapOption>(
                configuration.GetSection("OpenWeatherMap"));

            services.Configure<RestCountriesOption>(
                configuration.GetSection("RestCountries"));

            return services;
        }

        public static IServiceCollection AddHttpClients(this IServiceCollection services)
        {
            services.AddHttpClient<IWeatherService, WeatherService>();
            services.AddHttpClient<ICountryService, CountryService>();
            return services;
        }

        public static IServiceCollection AddAppMemoryCache(this IServiceCollection services)
        {
            services.AddMemoryCache();
            return services;
        }

        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "GloboClima Public Data API", Version = "v1" });
            });
            return services;
        }

        public static IServiceCollection AddAllowCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });
            return services;
        }
    }
}
