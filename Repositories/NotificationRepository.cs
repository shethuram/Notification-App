using Microsoft.EntityFrameworkCore;
using NotificationApp.Data;
using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.Repositories
{
    public class NotificationRepository
        : INotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Save(Notification notification)
        {
            _context.Notifications.Add(notification);

            _context.SaveChanges();
        }

        public List<Notification> GetAll()
        {
            return _context.Notifications
                .Include(n => n.User)
                .ToList();
        }
    }
}