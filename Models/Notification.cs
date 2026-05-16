using NotificationApp.Enums;

namespace NotificationApp.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Message { get; set; } = "";

        public DateTime SentDate { get; set; }

        public NotificationType Type { get; set; }

        // Navigation Property
        public User? User { get; set; }

        public override string ToString()
        {
            return
                $"Notification Id : {Id}\n" +
                $"User Id         : {UserId}\n" +
                $"Type            : {Type}\n" +
                $"Message         : {Message}\n" +
                $"Sent Date       : {SentDate}";
        }
    }
}