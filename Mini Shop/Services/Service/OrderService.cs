using Mini_Shop.Domain.Entities;
using Mini_Shop.Domain.Enums;
using Mini_Shop.Interfaces.Repositories;
using Mini_Shop.Interfaces.Services;
using Mini_Shop.Services.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Services.Service
{
    internal class OrderService : IOrderService

    {
        private readonly IUserRepositori _userRepositori;
        private readonly IOrderRepositori _orderRepositori;
        public OrderService(IOrderRepositori orderRepositori,IUserRepositori userRepositori)
        {
            _orderRepositori = orderRepositori;
            _userRepositori = userRepositori;
        }
        public Order CreateOrder(int customerId, List<OrderItem> items)
        {
            if (customerId <= 0 || items == null || items.Count == 0)
            {
                return null;
            }

            foreach (OrderItem item in items)
            {
                if (item.ProductId <= 0 ||
                    string.IsNullOrWhiteSpace(item.ProductName) ||
                    item.UnitPrice <= 0 ||
                    item.Quantity <= 0)
                {
                    return null;
                }
            }
            Order order = new Order(customerId);

            foreach (OrderItem item in items)
            {
                order.Items.Add(item);
            }

            _orderRepositori.Add(order);

            return order;
        }

        public List<Order> GetAllOrders(int adminId)
        {
            User user=_userRepositori.FindById(adminId);
            
            if (user == null || user.Role !=UserRole.Admin)
            {
                return new List<Order>();
            }
            return _orderRepositori.GetAll();
        }

        public List<Order> GetCustomerOrder(int customerId)
        {
            if (customerId <= 0)
            {
                return new List<Order>();
            }

            return _orderRepositori.GetByCustomerId(customerId);

        }

        public Order GetOrderById(int customerId, int orderId)
        {
            if (customerId <= 0 || orderId <= 0)
            {
                return null;
            }

            Order? order = _orderRepositori.GetById(orderId);

            if (order == null || order.CustomerId != customerId)
            {
                return null;
            }

            return order;
        }

        public bool UpdateOrderStatus(int adminId, int orderId, OrderStatus status)
        {
            // بررسی ادمین بودن کاربر
            User user = _userRepositori.FindById(adminId);

            if (user == null)
            {
                return false;
            }

            if (user.Role != UserRole.Admin)
            {
                return false;
            }

            // بررسی معتبر بودن وضعیت سفارش
            if (!Enum.IsDefined(typeof(OrderStatus), status))
            {
                return false;
            }

            // پیدا کردن سفارش
            Order order = _orderRepositori.GetById(orderId);

            if (order == null)
            {
                return false;
            }

            // تغییر وضعیت سفارش
            order.Status = status;

            // ذخیره تغییرات
            return _orderRepositori.Update(order);
        }
    }
}
