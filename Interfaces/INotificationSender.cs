using NotificationApp.Models;

namespace NotificationApp.Interfaces
{
    public interface INotificationSender
    {
        void Send(User user, Notification notification);
    }
}