using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;
namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ICountryRepository
    {
        Task<int?> InsertAsync(entity.CountryEntity entityToInsert);
        Task<entity.CountryEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.CountryEntity>> GetAllAsync();
        Task<IEnumerable<entity.CountryEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.CountryEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

        Task<IEnumerable<entity.CountryEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, string searchConditions = null);
    }
}
