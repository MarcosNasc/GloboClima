using GloboClimaLambda.FavoriteManager.Domain.Notifications;

namespace GloboClimaLambda.FavoriteManager.Domain.Interfaces
{
    public interface INotifiable
    {
        IReadOnlyCollection<Notification> Notifications { get; }
        bool IsValid { get; }
        void AddNotification(string key, string message);
        void AddNotification(Notification notification);
        void AddNotifications(IEnumerable<Notification> notifications);
    }
}
