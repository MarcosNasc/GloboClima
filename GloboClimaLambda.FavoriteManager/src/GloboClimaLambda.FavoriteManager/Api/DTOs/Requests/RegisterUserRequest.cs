using System.Text.RegularExpressions;

namespace GloboClimaLambda.FavoriteManager.Api.DTOs.Requests
{
    public record RegisterUserRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }

        public List<string> Validate()
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(Name))
                errors.Add("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(Email))
                errors.Add("Email é obrigatório.");
            else if (!IsValidEmail(Email))
                errors.Add("Email em formato inválido.");
            if (string.IsNullOrWhiteSpace(Password))
                errors.Add("Senha é obrigatória.");
            return errors;
        }

        private static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }
    }
}