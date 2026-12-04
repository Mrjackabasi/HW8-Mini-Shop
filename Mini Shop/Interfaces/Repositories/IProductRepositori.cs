using Mini_Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Repositories
{
     interface IProductRepositori
    {
        void Add(Product product);
        void Update(Product product);
        bool Delete(int id);
        List<Product> GetAll();
        Product? GetById(int id);

    }
}
