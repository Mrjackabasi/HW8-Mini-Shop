using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Services
{
     public interface IProductService
    {
        bool AddProduct(Product product);
        List<Product> GetProducts();
        Product? GetProductById(int id);
    }
}
