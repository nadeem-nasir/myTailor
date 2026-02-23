using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ITailorOrderItemMeasurementRepository
    {
        Task<int?> InsertAsync(entity.TailorOrderItemMeasurementEntity entityToInsert);
        Task<entity.TailorOrderItemMeasurementEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.TailorOrderItemMeasurementEntity>> GetAllAsync();
        Task<IEnumerable<entity.TailorOrderItemMeasurementEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.TailorOrderItemMeasurementEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
