using Npgsql;
using NotificationApp.Database;
using NotificationApp.Interfaces;
using NotificationApp.Models;
using NotificationApp.Enums;

namespace NotificationApp.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        public void Save(Notification notification)
        {
            using var connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                INSERT INTO notifications
                (
                    user_id,
                    message,
                    type,
                    sent_date
                )
                VALUES
                (
                    @userId,
                    @message,
                    @type,
                    @sentDate
                );
            ";

            using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@userId",
                notification.UserId);

            command.Parameters.AddWithValue(
                "@message",
                notification.Message);

            command.Parameters.AddWithValue(
                "@type",
                notification.Type.ToString());

            command.Parameters.AddWithValue(
                "@sentDate",
                notification.SentDate);

            command.ExecuteNonQuery();
        }

        public List<Notification> GetAll()
        {
            List<Notification> notifications = new();

            using var connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                SELECT *
                FROM notifications
                ORDER BY id;
            ";

            using var command =
                new NpgsqlCommand(query, connection);

            using var reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                notifications.Add(new Notification
                {
                    Id = reader.GetInt32(0),

                    UserId = reader.GetInt32(1),

                    Message = reader.GetString(2),

                    Type = Enum.Parse<NotificationType>(
                        reader.GetString(3)),

                    SentDate = reader.GetDateTime(4)
                });
            }

            return notifications;
        }
    }
}