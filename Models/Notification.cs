using NotificationApp.Enums;

namespace NotificationApp.Models
{
    public class Notification
    {
        public string Message { get; set; } = "";
        public DateTime SentDate { get; set; }
        public NotificationType Type { get; set; }

        public override string ToString()
        {
            return $"[{Type}] {Message} | Sent: {SentDate}";
        }
    }
}