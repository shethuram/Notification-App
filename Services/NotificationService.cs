using NotificationApp.Enums;
using NotificationApp.Exceptions;
using NotificationApp.Interfaces;
using NotificationApp.Models;
using NotificationApp.NotificationSenders;

namespace NotificationApp.Services
{
    public class NotificationService
    {
        private readonly INotificationRepository
            _notificationRepository;

        public NotificationService(
            INotificationRepository notificationRepository)
        {
            _notificationRepository =
                notificationRepository;
        }

        private INotificationSender
            GetSender(NotificationType type)
        {
            return type switch
            {
                NotificationType.Email =>
                    new EmailNotificationSender(),

                NotificationType.SMS =>
                    new SmsNotificationSender(),

                _ => throw new Exception(
                    "Invalid notification type")
            };
        }

        public void SendNotification(
            User user,
            string message,
            NotificationType type)
        {
            ValidateMessage(message, type);

            Notification notification = new()
            {
                UserId = user.Id,

                Message = message,

                Type = type,

                SentDate = DateTime.Now
            };

            INotificationSender sender =
                GetSender(type);

            sender.Send(user, notification);

            _notificationRepository.Save(notification);
        }

        private void ValidateMessage(
            string message,
            NotificationType type)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new InvalidMessageException(
                    "Message cannot be empty");
            }

            if (message.Length < 5)
            {
                throw new InvalidMessageException(
                    "Message should contain at least 5 characters");
            }

            if (type == NotificationType.SMS
                && message.Length > 160)
            {
                throw new InvalidMessageException(
                    "SMS cannot exceed 160 characters");
            }
        }

        public List<Notification>
            GetAllNotifications()
        {
            return _notificationRepository.GetAll();
        }
    }
}