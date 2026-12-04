using Mini_Shop.Domain.Entities;
using Mini_Shop.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Services.Repositories
{
    public class ProductRepositori(IStorage<Product> storage) : IProductRepositori
    {
        private readonly IStorage<Product> _storage = storage;

        public void Add(Product product)
        {
            int largestId = 0;
            foreach (Product savedProduct in _storage.GetAll())
            {
                if (savedProduct.Id > largestId)
                {
                    largestId = savedProduct.Id;
                }
            }
            product.Id = largestId + 1;
            _storage.Save(product);
        }

        public List<Product> GetAll()
        {
            return _storage.GetAll();
        }


        public Product? GetById(int id)
        {
            foreach (Product product in _storage.GetAll())
            {
                if (product.Id == id)
                { return product; }
            }
            return null;
        }
    }
}
