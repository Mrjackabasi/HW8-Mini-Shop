using Mini_Shop.Domain.Entities;
using Mini_Shop.Interfaces.Repositories;
using Mini_Shop.Interfaces.Services;
using System;
using System.Collections.Generic;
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
            if (user == null || string.IsNullOrWhiteSpace(user.UserName))
                {
                return false;

            }
            string userName= user.UserName.Trim();
            if(_userRepositori.FindByUserName(userName) != null)
            {
                return false;   
            }
            user.UserName = userName;
            _userRepositori.AddUser(user);
            return true;


        }


        public User? GetByUserName(string username)
        {
            if(string.IsNullOrWhiteSpace(username)) 
                throw new ArgumentNullException("username");
            return _userRepositori.FindByUserName(username.Trim());
        }
    }
}
