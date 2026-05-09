using NotificationApp.Enums;
using NotificationApp.Exceptions;
using NotificationApp.Models;
using NotificationApp.Services;

namespace NotificationApp.Presentation
{
    public class ConsoleUI
    {
        private readonly UserService _userService;

        private readonly NotificationService _notificationService;

        public ConsoleUI(
            UserService userService,
            NotificationService notificationService)
        {
            _userService = userService;
            _notificationService = notificationService;
        }

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Add User");
                Console.WriteLine("2. Send SMS");
                Console.WriteLine("3. Send Email");
                Console.WriteLine("4. View Notifications");
                Console.WriteLine("5. Exit");

                Console.Write("Choose: ");

                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddUser();
                            break;

                        case "2":
                            SendSMS();
                            break;

                        case "3":
                            SendEmail();
                            break;

                        case "4":
                            ViewNotifications();
                            break;

                        case "5":
                            return;

                        default:
                            Console.WriteLine("Invalid option");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nERROR: {ex.Message}");
                }
            }
        }

        private void AddUser()
        {
            User user = new();

            Console.Write("Enter Name: ");
            user.Name = Console.ReadLine() ?? "";

            Console.Write("Enter Email: ");
            user.Email = Console.ReadLine() ?? "";

            Console.Write("Enter Phone: ");
            user.Phone = Console.ReadLine() ?? "";

            User addedUser = _userService.AddUser(user);

            Console.WriteLine(
                $"User Added Successfully | ID: {addedUser.Id}");
        }

        private void SendSMS()
        {
            Console.Write("Enter Phone: ");

            string phone = Console.ReadLine() ?? "";

            User user = _userService.GetByPhone(phone);

            Console.Write("Enter Message: ");

            string message = Console.ReadLine() ?? "";

            _notificationService.SendNotification(
                user,
                message,
                NotificationType.SMS);
        }

        private void SendEmail()
        {
            Console.Write("Enter Email: ");

            string email = Console.ReadLine() ?? "";

            User user = _userService.GetByEmail(email);

            Console.Write("Enter Message: ");

            string message = Console.ReadLine() ?? "";

            _notificationService.SendNotification(
                user,
                message,
                NotificationType.Email);
        }

        private void ViewNotifications()
        {
            var notifications =
                _notificationService.GetAllNotifications();

            if (!notifications.Any())
            {
                Console.WriteLine("No notifications found");
                return;
            }

            Console.WriteLine("\n===== NOTIFICATIONS =====");

            foreach (var notification in notifications)
            {
                Console.WriteLine(notification);
            }
        }
    }
}