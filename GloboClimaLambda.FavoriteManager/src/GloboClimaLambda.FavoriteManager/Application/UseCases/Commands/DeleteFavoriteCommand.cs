using GloboClimaLambda.FavoriteManager.Application.Interfaces;
using GloboClimaLambda.FavoriteManager.Domain.Notifications;

namespace GloboClimaLambda.FavoriteManager.Application.UseCases.Commands
{
    public class DeleteFavoriteCommand : Notifiable , ICommand
    {
        public string UserId { get; set; }
        public string FavoriteKey { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(UserId))
                AddNotification(nameof(UserId), "UserId é obrigatório.");

            if (string.IsNullOrWhiteSpace(FavoriteKey))
                AddNotification(nameof(FavoriteKey), "FavoriteKey é obrigatório.");
        }
    }
}
