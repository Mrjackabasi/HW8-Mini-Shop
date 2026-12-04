using Mini_Shop.DataAccess;
using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Repositories
{
    public interface IUserRepositori
    {
         User? FindByUserName(string userName);
        User ? FindById(int id);
        List<User>GetAll();
        bool Update(User user);
        bool Delete(int id);
         void AddUser(User user);

    }
}
