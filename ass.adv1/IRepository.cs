using System;
using System.Collections.Generic;
using System.Text;

namespace ass.adv1
{
    public interface IRepository<T>
    {
        void Add(T entity);
        T GetById(int id);
        List<T> GetAll();
        void Delete(T entity);
    }
}
