using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;
namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ICityRepository
    {
        Task<int?> InsertAsync(entity.CityEntity entityToInsert);
        Task<entity.CityEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.CityEntity>> GetAllAsync();
        Task<IEnumerable<entity.CityEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.CityEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
        Task<IEnumerable<entity.CityEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int countryId = 1,string searchConditions = null);
    }
}
