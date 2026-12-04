using Mini_Shop.Domain.Entities;
using Mini_Shop.Domain.Enums;
using Mini_Shop.Interfaces.Repositories;
using Mini_Shop.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Mini_Shop.Services.Service
{
    class ProductService(IProductRepositori productRepositori, IUserRepositori userRepositori) : IProductService
    {
        private readonly IProductRepositori _productRepositori = productRepositori;
        private readonly IUserRepositori _userRepositori = userRepositori;

        public bool AddProduct(int id, Product product)
        {
            var user = _userRepositori.FindById(id);
            if (user == null || user.Role != UserRole.Admin)
            {
                return false;
            }
            if (product == null || string.IsNullOrWhiteSpace(product.ProductName))
            {
                return false;

            }
            product.ProductName = product.ProductName.Trim();
            _productRepositori.Add(product);
            return true;
        }

        public bool UpdateProduct(int adminId, Product product)
        {
            if (product == null)
                return false;

            var user = _userRepositori.FindById(adminId);

            if (user == null || user.Role != UserRole.Admin)
                return false;

            Product existingProduct = _productRepositori.GetById(product.Id);

            if (existingProduct == null)
                return false;

            if (string.IsNullOrWhiteSpace(product.ProductName) || product.Price <= 0)
                return false;

            existingProduct.ProductName = product.ProductName.Trim();
            existingProduct.Price = product.Price;
            existingProduct.ProductStatus = product.ProductStatus;
            existingProduct.Category = product.Category;

            _productRepositori.Update(existingProduct);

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

        public bool DeleteProduct(int adminId, int productId)
        {
            User user =_userRepositori.FindById(adminId);
            if(user == null) return false;

            if(user.Role !=UserRole.Admin) return false;

            return _productRepositori.Delete(productId);

        }
    }
}
