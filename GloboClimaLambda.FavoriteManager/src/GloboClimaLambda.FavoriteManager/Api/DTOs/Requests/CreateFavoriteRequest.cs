using GloboClimaLambda.FavoriteManager.Api.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Commands;
using GloboClimaLambda.FavoriteManager.Domain.Notifications;

namespace GloboClimaLambda.FavoriteManager.Api.DTOs.Requests
{
    public class CreateFavoriteRequest : Notifiable, IRequest<CreateFavoriteCommand>
    {
        public string UserId { get; init; }
        public string FavoriteType { get; init; }
        public string Data { get; init; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(UserId))
                AddNotification(nameof(UserId), "UserId é obrigatório.");
            if (string.IsNullOrWhiteSpace(FavoriteType))
                AddNotification(nameof(FavoriteType), "FavoriteType é obrigatório.");
            if (string.IsNullOrWhiteSpace(Data))
                AddNotification(nameof(Data), "Data é obrigatório.");
        }

        public CreateFavoriteCommand MapToCommandOrQuery()
        {
            return new CreateFavoriteCommand
            {
                UserId = UserId,
                FavoriteType = FavoriteType,
                Data = Data,
            };
        }
    }
}
