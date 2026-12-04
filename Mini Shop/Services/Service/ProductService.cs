using Mini_Shop.Domain.Entities;
using Mini_Shop.Interfaces.Repositories;
using Mini_Shop.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Mini_Shop.Services.Service
{
    class ProductService(IProductRepositori productRepositori) : IProductService
    {
        private readonly IProductRepositori _productRepositori = productRepositori;

        public bool AddProduct(Product product)
        {
            if (product == null || string.IsNullOrWhiteSpace(product.ProductName))
            {
                return false;

            }
            product.ProductName = product.ProductName.Trim();
            _productRepositori.Add(product);
            return true;
        }

        public Product? GetProductById(int id)
        {
            Product product = _productRepositori.GetById(id);

            if (product == null || product.ProductStatus != Domain.Enums.ProductStatus.InStock)
            {
                return null;
            }
            return product;

        }

        public List<Product> GetProducts()
        {
            return _productRepositori.GetAll();
        }
    }
}
