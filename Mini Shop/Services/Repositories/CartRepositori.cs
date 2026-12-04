using Mini_Shop.Domain.Entities;
using Mini_Shop.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Services.Repositories
{
    public class CartRepositori(IStorage<Cart> storage) : ICartRepositori

    {
        private readonly IStorage<Cart> _Storage = storage;

        public void Add(Cart cart)
        {
            _Storage.Save(cart);
        }

        public Cart? FindByCustomerId(int customerId)
        {
            foreach (Cart cart in _Storage.GetAll())
            {
                if (cart.CustomerId == customerId)
                {
                    return cart;
                }
            }
            return null;
        }
    }
}
