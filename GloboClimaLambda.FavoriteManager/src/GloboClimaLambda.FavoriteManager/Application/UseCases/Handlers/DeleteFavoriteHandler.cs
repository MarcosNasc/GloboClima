using System.ComponentModel.DataAnnotations;
using GloboClimaLambda.FavoriteManager.Application.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Commands;
using GloboClimaLambda.FavoriteManager.Domain.Interfaces;

namespace GloboClimaLambda.FavoriteManager.Application.UseCases.Handlers
{
    public class DeleteFavoriteHandler : IUseCaseHandler<DeleteFavoriteCommand>
    {
        private readonly IFavoriteRepository _repository;

        public DeleteFavoriteHandler(IFavoriteRepository repository)
        {
            _repository = repository;
        }

        public async Task HandleAsync(DeleteFavoriteCommand request)
        {
            request.Validate();
            if (!request.IsValid)
                throw new ValidationException(
                    string.Join("; ", request.Notifications.Select(n => $"{n.Key}: {n.Message}"))
                );

            await _repository.DeleteAsync(request.UserId, request.FavoriteKey);
        }
    }
}
