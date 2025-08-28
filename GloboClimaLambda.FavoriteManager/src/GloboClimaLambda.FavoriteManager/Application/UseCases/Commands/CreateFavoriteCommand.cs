using GloboClimaLambda.FavoriteManager.Application.Interfaces;
using GloboClimaLambda.FavoriteManager.Domain.Notifications;

namespace GloboClimaLambda.FavoriteManager.Application.UseCases.Commands
{
    public class CreateFavoriteCommand : Notifiable , ICommand
    {
        public string UserId { get; set; }
        public string FavoriteType { get; set; }
        public string Data { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(UserId))
                AddNotification(nameof(UserId), "UserId é obrigatório.");

            if (string.IsNullOrWhiteSpace(FavoriteType))
                AddNotification(nameof(FavoriteType), "FavoriteType é obrigatório.");

            if (string.IsNullOrWhiteSpace(Data))
                AddNotification(nameof(FavoriteType), "Data é obrigatório.");
        }
    }
}
