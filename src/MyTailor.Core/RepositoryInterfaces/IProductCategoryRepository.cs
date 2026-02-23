using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IProductCategoryRepository
    {
        Task<int?> InsertAsync(entity.ProductCategoryEntity entityToInsert);
        Task<entity.ProductCategoryEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.ProductCategoryEntity>> GetAllAsync();
        Task<IEnumerable<entity.ProductCategoryEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.ProductCategoryEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
