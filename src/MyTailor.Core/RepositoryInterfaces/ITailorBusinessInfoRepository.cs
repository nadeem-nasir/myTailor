using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ITailorBusinessInfoRepository
    {
        Task<int?> InsertAsync(entity.TailorBusinessInfoEntity entityToInsert);
        Task<entity.TailorBusinessInfoEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.TailorBusinessInfoEntity>> GetAllAsync();
        Task<IEnumerable<entity.TailorBusinessInfoEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.TailorBusinessInfoEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

        
        Task<IEnumerable<entity.TailorBusinessInfoEntity>> GetByNearLocationsAsync(int pageNumber, int rowsPerPage, double latitude, double longitude, int distanceInKilometers);
        Task<IEnumerable<entity.TailorBusinessInfoEntity>> GetByNearLocationsAsync(int pageNumber, int rowsPerPage, string cityName ="lahore");
        Task<bool> UpdateTailorLocationAsync(int identityUserId, double latitude, double longitude);
    }
}
