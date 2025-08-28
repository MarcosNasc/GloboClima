using GloboClima.Blazor.Options;
using GloboClima.Blazor.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

namespace GloboClima.Blazor.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _jsRuntime;
        private readonly ApiUrls _apiUrls;
        private const string TokenKey = "jwt_token";

        public AuthService(HttpClient httpClient, IJSRuntime jsRuntime, IOptions<ApiUrls> apiUrlsOptions)
        {
            _httpClient = httpClient;
            _jsRuntime = jsRuntime;
            _apiUrls = apiUrlsOptions.Value;
        }

        public async Task<bool> RegisterAsync(string name, string email, string password)
        {
            var payload = new { Name = name, Email = email, Password = password };
            var url = $"{_apiUrls.FavoriteManagerApi}/Auth/register";
            var response = await _httpClient.PostAsJsonAsync(url, payload);

            return response.StatusCode == HttpStatusCode.OK;
        }

        public event Action? AuthStateChanged;

        public async Task<bool> LoginAsync(string email, string password)
        {
            var payload = new { Email = email, Password = password };
            var url = $"{_apiUrls.FavoriteManagerApi}/Auth/login";
            var response = await _httpClient.PostAsJsonAsync(url, payload);

            if (response.StatusCode != HttpStatusCode.OK)
                return false;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("data").GetString();

            if (!string.IsNullOrWhiteSpace(token))
            {
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
                AuthStateChanged?.Invoke();
                return true;
            }
            return false;
        }

        public async Task<string?> GetTokenAsync()
        {
            return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", TokenKey);
        }

        public async Task LogoutAsync()
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            AuthStateChanged?.Invoke();
        }

        public async Task<string?> GetUserIdAsync()
        {
            var token = await GetTokenAsync();
            if (string.IsNullOrEmpty(token))
                return null;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var userId = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier || c.Type == "sub" || c.Type == "nameid")?.Value;

            return userId;
        }

        public async Task<string?> GetUserEmailAsync()
        {
            var token = await GetTokenAsync();
            if (string.IsNullOrEmpty(token))
                return null;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var email = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value;
            return email;
        }
    }   
}
