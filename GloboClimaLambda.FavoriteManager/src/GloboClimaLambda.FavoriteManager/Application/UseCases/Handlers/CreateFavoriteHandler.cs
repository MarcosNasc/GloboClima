using System.ComponentModel.DataAnnotations;
using GloboClimaLambda.FavoriteManager.Application.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Commands;
using GloboClimaLambda.FavoriteManager.Domain.Entities;
using GloboClimaLambda.FavoriteManager.Domain.Interfaces;

namespace GloboClimaLambda.FavoriteManager.Application.UseCases.Handlers
{
    public class CreateFavoriteHandler : IUseCaseHandler<CreateFavoriteCommand, Favorite>
    {
        private readonly IFavoriteRepository _repository;

        public CreateFavoriteHandler(IFavoriteRepository repository)
        {
            _repository = repository;
        }

        public async Task<Favorite> HandleAsync(CreateFavoriteCommand command)
        {
            command.Validate();
            if (!command.IsValid)
                throw new ValidationException(
                    string.Join("; ", command.Notifications.Select(n => $"{n.Key}: {n.Message}"))
                );

            var favorite = new Favorite(command.UserId, command.FavoriteType, command.Data);
            await _repository.SaveAsync(favorite);
            return favorite;
        }
    }
}
