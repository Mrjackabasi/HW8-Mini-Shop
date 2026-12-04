using Mini_Shop.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.DataAccess
{
    public  class InMemoryStorage<T> : IStorage<T>

    {
        private readonly List<T> _items = new List<T>();

        public List<T> Get()
        {
            List<T> items = new List<T>();

            foreach (T item in _items)
            {
                items.Add(item);
            }

            return items;
        }

        public void Save(T entity)
        {
            _items.Add(entity);
        }

        public void SaveAll(List<T> entities)
        {
            _items.Clear();

            foreach (T entity in entities)
            {
                _items.Add(entity);
            }
        }
    }
}
