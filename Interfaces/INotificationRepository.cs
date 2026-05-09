using NotificationApp.Models;

namespace NotificationApp.Interfaces
{
    public interface INotificationRepository
    {
        void Save(Notification notification);

        List<Notification> GetAll();
    }
}