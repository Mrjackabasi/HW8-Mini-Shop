using Mini_Shop.Domain.Entities;
using Mini_Shop.Domain.Enums;
using Mini_Shop.Interfaces.Repositories;
using Mini_Shop.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Mini_Shop.Services.Service
{
    class UserService : IUserService
    {
        private readonly IUserRepositori _userRepositori;
        public UserService(IUserRepositori userRepositori)

        {
            _userRepositori = userRepositori;
        }
        public bool AddUser(User user)
        {
            if(user == null || user is Admin|| string.IsNullOrWhiteSpace(user.UserName))
            {
                return false;
            }
            string userName = user.UserName.Trim();
            if (_userRepositori.FindByUserName(userName) != null)
            {
                return false;
            }
            user.UserName = userName;
            _userRepositori.AddUser(user);
            return true;


        }

        public bool AddAdmin(int id, Admin admin)
        {
            if (admin == null || string.IsNullOrWhiteSpace(admin.UserName))
            {
                return false;
            }

            if (_userRepositori.FindById(id) != null || admin.Role != UserRole.Admin)
            {
                return false;
            }
            if (admin.Role != UserRole.Admin)
            {
                return false;
            }
            string adminUserName = admin.UserName.Trim();
            if(_userRepositori.FindByUserName(adminUserName) != null)
            {
                return false;
            }
            _userRepositori.AddUser(admin);
            return true;

        }

        public User? GetByUserName(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentNullException("username");
            return _userRepositori.FindByUserName(username.Trim());
        }

        public List<User> GetAll(int adminId)
        {
            User admin = _userRepositori.FindById(adminId);
            if (admin == null)
            {
                return new List<User>();
            }
            if(admin.Role != UserRole.Admin)
            {
                return new List<User>();
            }

            return _userRepositori.GetAll();

        }

        public bool UpdateUser(int adminId, User user)
        {
            User admin=_userRepositori.FindById(adminId);

            if(admin == null) { return false; }

            if(admin.Role != UserRole.Admin) { return false; }

            if(user == null) { return false; }

            if (user.Id <= 0 || string.IsNullOrWhiteSpace(user.UserName))
            {
                return false;
            }
            User existing =_userRepositori.FindById(user.Id);

            if(existing == null)
            {  return false; }

            User duplicate = _userRepositori.FindByUserName(user.UserName.Trim());

            if(duplicate != null && duplicate.Id != user.Id)
            {
                return false;
            }

            user.UserName= user.UserName.Trim();

            user.Role=existing.Role;

            return _userRepositori.Update(user);
        }

        public bool DeleteUser(int adminId, int userId)
        {
            User admin = _userRepositori.FindById(adminId);
            if (admin == null) {return false; }

            if (admin.Role != UserRole.Admin) { return false; }
            if (userId == adminId) return false;
            User userTarget = _userRepositori.FindById(userId);

            if(userTarget == null) return false;
            if(userTarget.Role == UserRole.Admin) { return false; }

            return _userRepositori.Delete(userId);
        }
    }
}
