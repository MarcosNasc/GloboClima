using GloboClimaLambda.FavoriteManager.Api.Interfaces;
using GloboClimaLambda.FavoriteManager.Application.UseCases.Queries;
using GloboClimaLambda.FavoriteManager.Domain.Notifications;

namespace GloboClimaLambda.FavoriteManager.Api.DTOs.Requests
{
    public class GetUserFavoritesRequest : Notifiable, IRequest<GetUserFavoritesQuery>
    {
        public string UserId { get; set; }
        public string? FavoriteType { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(UserId))
                AddNotification(nameof(UserId), "UserId é obrigatório.");
        }

        public GetUserFavoritesQuery MapToCommandOrQuery()
        {
            return new GetUserFavoritesQuery
            {
                UserId = UserId,
                FavoriteType = FavoriteType
            };
        }
    }
}
