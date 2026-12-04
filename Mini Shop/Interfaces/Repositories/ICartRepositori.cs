using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Repositories
{
     interface ICartRepositori
    {
        Cart? FindByCustomerId(int customerId);
        void Add(Cart cart);

    }
}
