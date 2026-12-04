using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Repositories
{
    interface IOrderRepositori
    {
        void Add(Order order);
        Order GetById(int orderId);
        List<Order> GetAll();
        List<Order> GetByCustomerId(int customerId);
        bool Update(Order order);

    }
}
