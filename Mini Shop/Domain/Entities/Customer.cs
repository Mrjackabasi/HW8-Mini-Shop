using Mini_Shop.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Domain.Entities
{
    public class Customer:User
    {
        public CustomerStatus CustomerStatus { get; set; }

    }
}
