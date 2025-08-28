using GloboClimaLambda.FavoriteManager.Api.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Commands;
using GloboClimaLambda.FavoriteManager.Domain.Notifications;

namespace GloboClimaLambda.FavoriteManager.Api.DTOs.Requests
{
    public class DeleteFavoriteRequest : Notifiable, IRequest<DeleteFavoriteCommand>
    {
        public string UserId { get; set; }
        public string FavoriteId { get; set; }
        public string FavoriteType { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(UserId))
                AddNotification(nameof(UserId), "UserId é obrigatório.");
            if (string.IsNullOrWhiteSpace(FavoriteType))
                AddNotification(nameof(FavoriteType), "FavoriteType é obrigatório.");
            if (string.IsNullOrWhiteSpace(FavoriteId))
                AddNotification(nameof(FavoriteId), "FavoriteId é obrigatório.");
        }

        public DeleteFavoriteCommand MapToCommandOrQuery()
        {
            return new DeleteFavoriteCommand
            {
                UserId = UserId,
                FavoriteKey = $"{FavoriteType}#{FavoriteId}",
            };
        }
    }
}
