using Microsoft.EntityFrameworkCore;
using NotificationApp.Data;
using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public User Add(User user)
        {
            _context.Users.Add(user);

            _context.SaveChanges();

            return user;
        }

        public User? GetById(int id)
        {
            return _context.Users
                .FirstOrDefault(u => u.Id == id);
        }

        public User? GetByEmail(string email)
        {
            return _context.Users
                .FirstOrDefault(u => u.Email == email);
        }

        public User? GetByPhone(string phone)
        {
            return _context.Users
                .FirstOrDefault(u => u.Phone == phone);
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public bool Delete(int id)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return false;
            }

            _context.Users.Remove(user);

            _context.SaveChanges();

            return true;
        }
    }
}