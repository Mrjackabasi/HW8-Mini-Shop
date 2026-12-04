using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Repositories
{
     interface IProductRepositori
    {
        void Add(Product product);
        List<Product> GetAll();
        Product? GetById(int id);

    }
}
