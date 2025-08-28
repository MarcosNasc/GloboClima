using GloboClimaLambda.FavoriteManager.Api.DTOs.Requests;
using GloboClimaLambda.FavoriteManager.Application;
using GloboClimaLambda.FavoriteManager.Application.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Commands;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Queries;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GloboClimaLambda.FavoriteManager.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly IUseCaseHandler<CreateFavoriteCommand, Favorite> _createFavoriteHandler;
        private readonly IUseCaseHandler<GetFavoriteQuery, Favorite> _getFavoriteHandler;
        private readonly IUseCaseHandler<GetUserFavoritesQuery, List<Favorite>> _getUserFavoritesHandler;
        private readonly IUseCaseHandler<DeleteFavoriteCommand> _deleteFavoriteHandler;
        private readonly ILogger<FavoritesController> _logger;

        public FavoritesController(
            IUseCaseHandler<CreateFavoriteCommand, Favorite> createFavoriteHandler,
            IUseCaseHandler<GetFavoriteQuery, Favorite> getFavoriteHandler,
            IUseCaseHandler<GetUserFavoritesQuery, List<Favorite>> getUserFavoritesHandler,
            IUseCaseHandler<DeleteFavoriteCommand> deleteFavoriteHandler,
            ILogger<FavoritesController> logger
            )
        {
            _logger = logger;
            _createFavoriteHandler = createFavoriteHandler;
            _getFavoriteHandler = getFavoriteHandler;
            _getUserFavoritesHandler = getUserFavoritesHandler;
            _deleteFavoriteHandler = deleteFavoriteHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateFavorite(CreateFavoriteRequest request)
        {
            _logger.LogInformation("Iniciando criação de favorito para o usuário {UserId} do tipo {FavoriteType}", request.UserId, request.FavoriteType);

            request.Validate();

            if (!request.IsValid)
            {
                var errors = request.Notifications.Select(n => n.Message).ToList();
                _logger.LogWarning("Falha de validação ao criar favorito para o usuário {UserId}: {Errors}", request.UserId, string.Join(", ", errors));
                return BadRequest(Result<Favorite>.Fail("Dados inválidos", errors));
            }

            var command = request.MapToCommandOrQuery();

            try
            {
                var favorite = await _createFavoriteHandler.HandleAsync(command);

                if (favorite == null)
                {
                    _logger.LogError("Erro ao criar favorito para o usuário {UserId}: retorno nulo do handler", request.UserId);
                    return StatusCode(500, Result<Favorite>.Fail("Erro ao criar favorito."));
                }

                _logger.LogInformation("Favorito criado com sucesso: {@Favorite}", favorite);
                return CreatedAtAction(
                    nameof(GetFavorite),
                    new
                    {
                        UserId = favorite.UserId,
                        FavoriteType = favorite.FavoriteType,
                        FavoriteId = favorite.Id
                    },
                    Result<Favorite>.Ok(favorite, $"Favorito {favorite.Id} criado com sucesso")
                );
            }
            catch (ValidationException ex)
            {
                _logger.LogError(ex, "Erro de validação enquanto criava o favorito para o usuário {UserId}", request.UserId);
                return BadRequest(Result<Favorite>.Fail("Erro de validação", new List<string> { ex.Message }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao criar favorito para o usuário {UserId}", request.UserId);
                return StatusCode(500, Result<Favorite>.Fail("Erro ao criar favorito."));
            }
        }

        [HttpGet("{userId}/{favoriteType}/{favoriteId}")]
        public async Task<IActionResult> GetFavorite(string userId, string favoriteType, string favoriteId)
        {
            _logger.LogInformation("Buscando favorito {FavoriteId} do tipo {FavoriteType} para o usuário {UserId}", favoriteId, favoriteType, userId);

            var request = new GetFavoriteRequest
            {
                UserId = userId,
                FavoriteType = favoriteType,
                FavoriteId = favoriteId
            };

            request.Validate();
            if (!request.IsValid)
            {
                var errors = request.Notifications.Select(n => n.Message).ToList();
                _logger.LogWarning("Falha de validação ao buscar favorito {FavoriteId} para o usuário {UserId}: {Errors}", favoriteId, userId, string.Join(", ", errors));
                return BadRequest(Result<Favorite>.Fail("Dados inválidos", errors));
            }

            var query = request.MapToCommandOrQuery();

            try
            {
                var favorite = await _getFavoriteHandler.HandleAsync(query);

                if (favorite == null)
                {
                    _logger.LogWarning("Favorito {FavoriteId} do usuário {UserId} não encontrado", favoriteId, userId);
                    return NotFound(Result<Favorite>.Fail($"Favorito {request.FavoriteId} do usuário {request.UserId} não encontrado."));
                }

                _logger.LogInformation("Favorito {FavoriteId} do usuário {UserId} encontrado", favoriteId, userId);
                return Ok(Result<Favorite>.Ok(favorite, "Favorito Encontrado"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao buscar o favorito {FavoriteId} para o usuário {UserId}", favoriteId, userId);
                return StatusCode(500, Result<Favorite>.Fail("Erro ao buscar favorito."));
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserFavorites(string userId, string? favoriteType = null)
        {
            _logger.LogInformation("Buscando favoritos do usuário {UserId} do tipo {FavoriteType}", userId, favoriteType);

            var request = new GetUserFavoritesRequest
            {
                UserId = userId,
                FavoriteType = favoriteType
            };

            request.Validate();
            if (!request.IsValid)
            {
                var errors = request.Notifications.Select(n => n.Message).ToList();
                _logger.LogWarning("Falha de validação ao buscar favoritos do usuário {UserId}: {Errors}", userId, string.Join(", ", errors));
                return BadRequest(Result<IList<Favorite>>.Fail("Dados inválidos", errors));
            }

            var query = request.MapToCommandOrQuery();

            try
            {
                var favorites = await _getUserFavoritesHandler.HandleAsync(query);

                if (favorites == null || !favorites.Any())
                {
                    _logger.LogInformation("Nenhum favorito encontrado para o usuário {UserId}", userId);
                    return Ok(Result<IList<Favorite>>.Ok(favorites, $"Nenhum favorito encontrado para o usuário {request.UserId}."));
                }

                _logger.LogInformation("{Count} favoritos encontrados para o usuário {UserId}", favorites.Count, userId);
                return Ok(Result<IList<Favorite>>.Ok(favorites, "User favorites found."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao buscar favoritos para o usuário {UserId}", userId);
                return StatusCode(500, Result<IList<Favorite>>.Fail("Erro ao buscar favoritos."));
            }
        }

        [HttpDelete("{userId}/{favoriteType}/{favoriteId}")]
        public async Task<IActionResult> DeleteFavorite(string userId, string favoriteType, string favoriteId)
        {
            _logger.LogInformation("Tentando deletar favorito {FavoriteId} do tipo {FavoriteType} para o usuário {UserId}", favoriteId, favoriteType, userId);

            var request = new DeleteFavoriteRequest
            {
                UserId = userId,
                FavoriteType = favoriteType,
                FavoriteId = favoriteId
            };

            request.Validate();
            if (!request.IsValid)
            {
                var errors = request.Notifications.Select(n => n.Message).ToList();
                _logger.LogWarning("Falha de validação ao deletar favorito {FavoriteId} para o usuário {UserId}: {Errors}", favoriteId, userId, string.Join(", ", errors));
                return BadRequest(Result<Favorite>.Fail("Dados inválidos", errors));
            }

            var command = request.MapToCommandOrQuery();

            try
            {
                await _deleteFavoriteHandler.HandleAsync(command);
                _logger.LogInformation("Favorito {FavoriteId} do usuário {UserId} deletado com sucesso", favoriteId, userId);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                _logger.LogError(ex, "Erro de validação enquanto deletava o favorito {FavoriteId} para o usuário {UserId}", favoriteId, userId);
                return BadRequest(Result<Favorite>.Fail("Erro de validação", new List<string> { ex.Message }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao deletar o favorito {FavoriteId} para o usuário {UserId}", favoriteId, userId);
                return StatusCode(500, Result<Favorite>.Fail("Erro ao deletar favorito."));
            }
        }
    }
}
