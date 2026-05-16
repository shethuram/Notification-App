using Microsoft.EntityFrameworkCore;
using NotificationApp.Models;

namespace NotificationApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=notificationdb;Username=postgres;Password=Shethu@2128");
        }
    }
}