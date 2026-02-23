using System.Collections.Generic;
using MyTailor.Core.SharedKernel;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        T GetById(int id);
        List<T> List();
        T Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}