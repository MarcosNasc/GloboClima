namespace GloboClima.Blazor.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(string name, string email, string password);
        Task<bool> LoginAsync(string email, string password);
        Task<string?> GetTokenAsync();
        Task LogoutAsync();
        Task<string?> GetUserIdAsync();
        Task<string?> GetUserEmailAsync();
    }
}
