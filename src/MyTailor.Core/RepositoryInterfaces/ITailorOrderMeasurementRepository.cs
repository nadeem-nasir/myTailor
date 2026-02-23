using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ITailorOrderMeasurementRepository
    {
        Task<int?> InsertAsync(entity.TailorOrderMeasurementEntity entityToInsert);
        Task<entity.TailorOrderMeasurementEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.TailorOrderMeasurementEntity>> GetAllAsync();
        Task<IEnumerable<entity.TailorOrderMeasurementEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.TailorOrderMeasurementEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
        Task<IEnumerable<entity.TailorOrderMeasurementEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int countryId = 1, string searchConditions = null);
        Task<bool> UpdateAsync(int orderId, IEnumerable<entity.TailorOrderMeasurementEntity> entityToUpdate);
    }
}
