using GloboClimaLambda.FavoriteManager.Api.DTOs.Requests;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace GloboClimaLambda.FavoriteManager.IntegrationTests
{
    public static class AuthTestHelpers
    {
        public static async Task<(HttpResponseMessage Response, string? Token)> AuthenticateAndGetTokenAsync(HttpClient client, string email, string password)
        {
            var loginRequest = new LoginUserRequest
            {
                Email = email,
                Password = password
            };

            var loginResponse = await client.PostAsJsonAsync("/auth/login", loginRequest);

            string? token = null;
            if (loginResponse.StatusCode == HttpStatusCode.OK)
            {
                using var stream = await loginResponse.Content.ReadAsStreamAsync();
                using var jsonDoc = await JsonDocument.ParseAsync(stream);

                if (jsonDoc.RootElement.TryGetProperty("data", out var dataElement))
                {
                    token = dataElement.GetString();
                }
            }

            return (loginResponse, token);
        }

        public static async Task<HttpResponseMessage> RegisterUserAsync(HttpClient client, string name, string email, string password)
        {
            var registerRequest = new RegisterUserRequest
            {
                Name = name,
                Email = email,
                Password = password
            };
            return await client.PostAsJsonAsync("/auth/register", registerRequest);
        }
    }
}
