using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Services
{
   public  interface IUserService
    {
        bool AddUser(User user);
        bool AddAdmin(int  id,Admin admin);
        User? GetByUserName(string username);
        List<User> GetAll(int adminId);
        bool UpdateUser(int adminId,User user);
        bool DeleteUser(int adminId, int userId);
    }
}
