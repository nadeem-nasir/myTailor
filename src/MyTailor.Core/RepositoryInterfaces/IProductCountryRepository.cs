using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface  IProductCountryRepository
    {
        Task<int?> InsertAsync(entity.ProductCountryEntity entityToInsert);
        Task<entity.ProductCountryEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.ProductCountryEntity>> GetAllAsync();
        Task<IEnumerable<entity.ProductCountryEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.ProductCountryEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
        Task<IEnumerable<entity.ProductCountryEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int countryId = 1, string searchConditions = null);
    }
}
