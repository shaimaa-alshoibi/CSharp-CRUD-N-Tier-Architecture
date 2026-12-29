using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD_WithArch_NTier.DAL
{
    public interface IGenericRepository<T> where T : class
    {
        List<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        T? GetById(int id);

    }
}
