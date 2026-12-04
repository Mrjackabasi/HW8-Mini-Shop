using Mini_Shop.Domain.Entities;
using Mini_Shop.Domain.Enums;
using Mini_Shop.Interfaces.Services;

namespace Mini_Shop.Services.Service
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserService _userService;

        public AuthenticationService(IUserService userService)
        {
            _userService = userService;
        }

        public bool Register(string username, string password ,UserRole role)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }
            
        
            var user = new User
            {
                UserName = username.Trim(),
                Password = password,
                Role = role,
                AccountStatus = AccountStatus.Active,
                CustomerStatus = CustomerStatus.RegularCustomer
            };

            return _userService.AddUser(user);


        }

        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            User? user = _userService.GetByUserName(username);

            if (user == null)
            {
                return null;
            }

            if (user.Password != password)
            {
                return null;
            }

            if (user.AccountStatus != AccountStatus.Active)
            {
                return null;
            }

            return user;
        }
    }
}