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
         void AddUser(User user);

    }
}
