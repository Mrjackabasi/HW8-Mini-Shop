using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Services
{
     public interface IProductService
    {
        bool AddProduct(int id,Product product);
        List<Product> GetProducts();
        bool UpdateProduct(int adminId,Product product);
        bool DeleteProduct(int adminId,int productId);
        Product? GetProductById(int id);
    }
}
