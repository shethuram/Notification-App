using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly Dictionary<string, User> _users = new();

        private int _idCounter = 1;

        public User Add(User user)
        {
            user.Id = _idCounter.ToString();

            _users[user.Id] = user;

            _idCounter++;

            return user;
        }

        public User? GetById(string id)
        {
            return _users.GetValueOrDefault(id);
        }

        public User? GetByEmail(string email)
        {
            return _users.Values
                .FirstOrDefault(u => u.Email.Equals(email,
                    StringComparison.OrdinalIgnoreCase));
        }

        public User? GetByPhone(string phone)
        {
            return _users.Values
                .FirstOrDefault(u => u.Phone == phone);
        }

        public List<User> GetAll()
        {
            return _users.Values.ToList();
        }

        public bool Delete(string id)
        {
            return _users.Remove(id);
        }
    }
}