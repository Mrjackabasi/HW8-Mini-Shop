using Mini_Shop.Domain.Entities;
using Mini_Shop.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Services.Repositories
{
    public class UserRepositori : IUserRepositori
    {
        private readonly IStorage<User> _storage;
        public UserRepositori(IStorage<User> storage)
        {
            _storage = storage;
        }
        public void AddUser(User user)
        {
            int LargestId = 0;
            foreach (User savedUser in _storage.GetAll())
            {
                if (savedUser.Id > LargestId)
                {
                    LargestId = savedUser.Id;
                }
            }
            user.Id = LargestId + 1;
            _storage.Save(user);
        }

        public User? FindByUserName(string userName)
        {
            foreach (User user in _storage.GetAll())
            {
                if (user.UserName == userName)
                { return user; }
            }
            return null;
        }
    }
}
