using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Services
{
    public interface IOrderService
    {
        Order CreateOrder(int customerId, List<OrderItem> items);
        Order GetOrderById(int customerId , int orderId);
        List<Order> GetCustomerOrder(int customerId);
    }
}
