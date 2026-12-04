using Mini_Shop.Domain.Entities;
using Mini_Shop.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Services.Repositories
{
    public class OrderRepositori : IOrderRepositori
    {
        private readonly IStorage<Order> _storage;
        public OrderRepositori(IStorage<Order> storage)
        {
            _storage = storage;
        }
        public void Add(Order order)
        {
            int largestId = 0;

            foreach (Order saveOrder in _storage.Get())
            {
                if (saveOrder.Id > largestId)
                {
                    largestId = saveOrder.Id;
                }
            }

            order.Id = largestId + 1;
            _storage.Save(order);
        }
        public List<Order> GetAll()
        {
            return _storage.Get();
        }
        public List<Order> GetByCustomerId(int customerId)
        {
            List<Order> result = new List<Order>();

            foreach (Order order in _storage.Get())
            {
                if (order.CustomerId == customerId)
                {
                    result.Add(order);
                }
            }

            return result;
        }

        public Order GetById(int orderId)
        {
            foreach (Order order in _storage.Get())
            {
                if (order.Id == orderId)
                {
                    return order;
                }
            }

            return null;
        }
        public bool Update(Order order)
        {
            List<Order> orders = _storage.Get();
            foreach (Order current in orders)
            {
                if (current.Id == order.Id) { orders.Remove(current); orders.Add(order); _storage.SaveAll(orders); return true; }
            }
            return false;
        }
    }
}
