using NotificationApp.Data;
using NotificationApp.Presentation;
using NotificationApp.Repositories;
using NotificationApp.Services;

namespace NotificationApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new AppDbContext();

            var userRepository =
                new UserRepository(context);

            var notificationRepository =
                new NotificationRepository(context);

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