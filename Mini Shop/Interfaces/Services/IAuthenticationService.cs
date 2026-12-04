using Mini_Shop.Domain.Entities;
using Mini_Shop.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Services
{
    public interface IAuthenticationService
    {
        User? Login(string username, string password);
        bool Register(string username, string password);
    }
}
