using GloboClimaLambda.FavoriteManager.Api.DTOs.Requests;
using GloboClimaLambda.FavoriteManager.Api.Interfaces;
using GloboClimaLambda.FavoriteManager.Application;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GloboClimaLambda.FavoriteManager.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            _logger.LogInformation("Tentativa de registro para o e-mail: {Email}", request.Email);

            var errors = request.Validate();
            if (errors.Any())
            {
                _logger.LogWarning("Falha na validação do registro para o e-mail: {Email}. Erros: {Errors}", request.Email, string.Join(", ", errors));
                return BadRequest(Result<object>.Fail("Dados inválidos", errors));
            }

            var user = new User(request.Name,request.Email,request.Password);

            var success = await _authService.RegisterAsync(user);
            if (!success)
            {
                _logger.LogWarning("Registro falhou: usuário já cadastrado para o e-mail: {Email}", request.Email);
                return BadRequest(Result<object>.Fail("Usuário já cadastrado."));
            }

            _logger.LogInformation("Usuário registrado com sucesso: {Email}", request.Email);
            return Ok(Result<object>.Ok(null, "Usuário cadastrado com sucesso."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserRequest request)
        {
            _logger.LogInformation("Tentativa de login para o e-mail: {Email}", request.Email);

            var errors = request.Validate();
            if (errors.Any())
            {
                _logger.LogWarning("Falha na validação do login para o e-mail: {Email}. Erros: {Errors}", request.Email, string.Join(", ", errors));
                return BadRequest(Result<object>.Fail("Dados inválidos", errors));
            }

            var token = await _authService.AuthenticateAsync(request.Email, request.Password);
            if (token == null)
            {
                _logger.LogWarning("Login falhou para o e-mail: {Email}", request.Email);
                return Unauthorized(Result<object>.Fail("Usuário ou senha inválidos."));
            }

            _logger.LogInformation("Login realizado com sucesso para o e-mail: {Email}", request.Email);
            return Ok(Result<string>.Ok(token, "Login realizado com sucesso."));
        }
    }
}