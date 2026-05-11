using NotificationApp.Models;

namespace NotificationApp.Interfaces
{
    public interface IUserRepository
    {
        User Add(User user);

        User? GetById(int id);

        User? GetByEmail(string email);

        User? GetByPhone(string phone);

        List<User> GetAll();

        bool Delete(int id);
    }
}