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
            foreach (Product savedProduct in _storage.Get())
            {
                if (savedProduct.Id > largestId)
                {
                    largestId = savedProduct.Id;
                }
            }
            product.Id = largestId + 1;
            _storage.Save(product);
        }
        public void Update(Product product)
        {
            List<Product> products = _storage.Get();
            foreach (Product item in products)
            {
                if(item.Id == product.Id)
                {
                    item.ProductName = product.ProductName;
                    item.Price = product.Price;
                    item.ProductStatus = product.ProductStatus;
                    item.Category = product.Category;
                    _storage.SaveAll(products);
                    return;
                }

            }

        }
        public bool Delete(int id)
        {
            List<Product> products=_storage.Get();
            Product product = null;
            foreach(Product itme in  products)
            {
                if(itme.Id == id)
                {
                    product = itme;
                    break;
                }
            }
            products.Remove(product);
            _storage.SaveAll(products);
            return true;

        }
        public List<Product> GetAll()
        {
            return _storage.Get();
        }
        public Product? GetById(int id)
        {
            foreach (Product product in _storage.Get())
            {
                if (product.Id == id)
                { return product; }
            }
            return null;
        }
    }
}
