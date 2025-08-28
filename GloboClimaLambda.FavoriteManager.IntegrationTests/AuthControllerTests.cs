using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace GloboClimaLambda.FavoriteManager.IntegrationTests
{
    public class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        private const string Name = "Teste Integração";
        private string Email = $"{Guid.NewGuid().ToString()}@teste-integracao.com";
        private const string Password = "testeIntegração";

        public AuthControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task RegisterUser_ReturnsOk()
        {
            // Act
            var response = await AuthTestHelpers.RegisterUserAsync(_client, Name, Email, Password);

            // Assert
            Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        }

        [Fact]
        public async Task AuthenticateUser_ReturnsToken()
        {
            // Arrange
            await AuthTestHelpers.RegisterUserAsync(_client, Name, Email, Password);

            // Act
            var response = await AuthTestHelpers.AuthenticateAndGetTokenAsync(_client, Email, Password);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.Response.StatusCode);
            Assert.False(string.IsNullOrEmpty(response.Token));
        }
    }
}