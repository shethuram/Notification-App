using NotificationApp.Exceptions;
using NotificationApp.Helpers;
using NotificationApp.Interfaces;
using NotificationApp.Models;

namespace NotificationApp.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User AddUser(User user)
        {
            if (!ValidationHelper.IsValidEmail(user.Email))
            {
                throw new InvalidEmailException();
            }

            if (!ValidationHelper.IsValidPhone(user.Phone))
            {
                throw new InvalidPhoneException();
            }

            return _userRepository.Add(user);
        }

        public User GetByEmail(string email)
        {
            var user = _userRepository.GetByEmail(email);

            if (user == null)
            {
                throw new UserNotFoundException();
            }

            return user;
        }

        public User GetByPhone(string phone)
        {
            var user = _userRepository.GetByPhone(phone);

            if (user == null)
            {
                throw new UserNotFoundException();
            }

            return user;
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.GetAll();
        }
    }
}