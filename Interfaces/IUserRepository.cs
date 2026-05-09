using NotificationApp.Models;

namespace NotificationApp.Interfaces
{
    public interface IUserRepository
    {
        User Add(User user);

        User? GetById(string id);

        User? GetByEmail(string email);

        User? GetByPhone(string phone);

        List<User> GetAll();

        bool Delete(string id);
    }
}