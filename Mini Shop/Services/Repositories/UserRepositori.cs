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
            foreach (User savedUser in _storage.Get())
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
            foreach (User user in _storage.Get())
            {
                if (user.UserName == userName)
                { return user; }
            }
            return null;
        }
         public User? FindById(int id)
        {
            foreach (User user in _storage.Get())
            {
                if (user.Id == id)
                { return user; }
            }
            return null;
        }

        public List<User> GetAll()
        {
           return _storage.Get();
        }

        public bool Update(User user)
        {
           List<User> users = _storage.Get();
            foreach(User currentUser in users)
            {
                if(currentUser.Id == user.Id)
                {
                    users.Remove(currentUser);
                    users.Add(user);
                    _storage.SaveAll(users);
                    return true;
                }    
            }
            return false;
        }

        public bool Delete(int id)
        {
            List<User> users = _storage.Get(); User? target = null;
            foreach (User user in users) if (user.Id == id) { target = user; break; }
            if (target == null) return false;
            users.Remove(target); _storage.SaveAll(users); return true;
        }
    }
}
