using Mini_Shop.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.DataAccess
{
    public  class InMemoryStorage<T> : IStorage<T>

    {
        private static readonly List<T> _item=new List<T>();
        public List<T> GetAll()
        {
            return new List<T>(_item);
        }


        public void Save(T entity)
        {
            _item.Add(entity);
        }
    }
}
