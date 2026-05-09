using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.NotificationSenders
{
    public class EmailNotificationSender : INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine("\nEMAIL SENT");
            Console.WriteLine($"To: {user.Email}");
            Console.WriteLine($"Message: {notification.Message}");
        }
    }
}