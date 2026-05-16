using Npgsql;
using NotificationApp.Database;
using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        public User Add(User user)
        {
            using var connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                INSERT INTO users(name, email, phone)
                VALUES(@name, @email, @phone)
                RETURNING id;
            ";

            using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("@name", user.Name);
            command.Parameters.AddWithValue("@email", user.Email);
            command.Parameters.AddWithValue("@phone", user.Phone);

            int id = (int)command.ExecuteScalar();

            user.Id = id;

            return user;
        }

        public User? GetByEmail(string email)
        {
            using var connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                SELECT *
                FROM users
                WHERE email = @email;
            ";

            using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("@email", email);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Phone = reader.GetString(3)
                };
            }

            return null;
        }

        public User? GetByPhone(string phone)
        {
            using var connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                SELECT *
                FROM users
                WHERE phone = @phone;
            ";

            using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("@phone", phone);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Phone = reader.GetString(3)
                };
            }

            return null;
        }

        public List<User> GetAll()
        {
            List<User> users = new();

            using var connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = "SELECT * FROM users;";

            using var command =
                new NpgsqlCommand(query, connection);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Phone = reader.GetString(3)
                });
            }

            return users;
        }

        public bool Delete(int id)
        {
            using var connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                DELETE FROM users
                WHERE id = @id;
            ";

            using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public User? GetById(int id)
        {
            using var connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                SELECT *
                FROM users
                WHERE id = @id;
            ";

            using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Phone = reader.GetString(3)
                };
            }

            return null;
        }
    }
}