using NotificationApp.Presentation;
using NotificationApp.Repositories;
using NotificationApp.Services;

namespace NotificationApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var userRepository =
                new UserRepository();

            var notificationRepository =
                new NotificationRepository();

            var userService =
                new UserService(userRepository);

            var notificationService =
                new NotificationService(
                    notificationRepository);

            var ui = new ConsoleUI(
                userService,
                notificationService);

            ui.Start();
        }
    }
}