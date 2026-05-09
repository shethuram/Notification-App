using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.NotificationSenders
{
    public class SmsNotificationSender : INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine("\nSMS SENT");
            Console.WriteLine($"To: {user.Phone}");
            Console.WriteLine($"Message: {notification.Message}");
        }
    }
}