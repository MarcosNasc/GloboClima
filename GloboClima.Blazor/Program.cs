using GloboClima.Blazor;
using GloboClima.Blazor.Options;
using GloboClima.Blazor.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using System.Text.Json;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        try
        {
            using var http = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            using var response = await http.GetStreamAsync("appsettings.json");
            var config = await JsonSerializer.DeserializeAsync<JsonElement>(response);

            var publicDataApiUrl = config.GetProperty("ApiUrls").GetProperty("PublicDataApi").GetString();
            var favoriteManagerApiUrl = config.GetProperty("ApiUrls").GetProperty("FavoriteManagerApi").GetString();

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            builder.Services.AddMudServices();

            builder.Services.Configure<ApiUrls>(
                    builder.Configuration.GetSection("ApiUrls"));

            builder.Services.AddHttpClient("PublicDataApi", (sp, client) =>
            {
                var apiUrls = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ApiUrls>>().Value;
                client.BaseAddress = new Uri(apiUrls.PublicDataApi);
                //client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
            });

            builder.Services.AddTransient<JwtAuthorizationMessageHandler>();
            builder.Services.AddHttpClient("FavoriteManagerApi", (sp, client) =>
            {
                var apiUrls = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ApiUrls>>().Value;
                client.BaseAddress = new Uri(apiUrls.FavoriteManagerApi);
                //client.DefaultRequestHeaders.Add("ngrok-skip-browser-warning", "true");
            }).AddHttpMessageHandler<JwtAuthorizationMessageHandler>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao carregar configuração: {ex.Message}");
            throw;
        }

        builder.Services.AddScoped<AuthService>();
        builder.Services.AddScoped<FavoriteService>();
        builder.Services.AddScoped<WeatherService>();
        builder.Services.AddScoped<CountryService>();

        await builder.Build().RunAsync();
    }
}