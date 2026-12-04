using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Interfaces.Repositories
{
    public interface IStorage<T>
    {
         void Save(T entity);
        void SaveAll(List<T> entity);
        List<T> Get();

    }
}
