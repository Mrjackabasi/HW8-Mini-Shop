using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Services
{
   public  interface IUserService
    {
        bool AddUser(User user);
        User? GetByUserName(string username);
    }
}
