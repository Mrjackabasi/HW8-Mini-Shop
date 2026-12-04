using Mini_Shop.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Domain.Entities
{
    public class User:BaseEntities
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string  Password { get; set; }
         public AccountStatus AccountStatus { get; set; }
        public UserRole Role { get; set; }


    }
}
