using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface  IProductRepository
    {
        Task<int?> InsertAsync(entity.ProductEntity entityToInsert);
        Task<entity.ProductEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.ProductEntity>> GetAllAsync();
        Task<IEnumerable<entity.ProductEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.ProductEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id, int countryId);
        Task<IEnumerable<entity.ProductEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId , string searchConditions = null, int countryId= 0);
    }
}
