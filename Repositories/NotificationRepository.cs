using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly List<Notification> _notifications = new();

        public void Save(Notification notification)
        {
            _notifications.Add(notification);
        }

        public List<Notification> GetAll()
        {
            return _notifications;
        }
    }
}