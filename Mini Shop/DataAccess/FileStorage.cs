using Mini_Shop.Interfaces.Repositories;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.DataAccess
{
    public class FileStorage<T> : IStorage<T>
    {
        private readonly string _path;
        public FileStorage(string path)
        {
            _path = path;
                
                }

        public List<T> Get()
        {
            if (string.IsNullOrEmpty(_path) || !File.Exists(_path))
            {
                return new List<T>();
            }
            string result=File.ReadAllText(_path);
            var entities=JsonConvert.DeserializeObject<List<T>>(result);
            return entities;
        }

        public void Save(T entity)
        {
            var result=Get();
            result.Add(entity);
            SaveAll(result);
        }

        public void SaveAll(List<T> entity)
        {
            string resultJson=JsonConvert.SerializeObject(entity);
            File.WriteAllText(_path, resultJson);
        }
    }
}
