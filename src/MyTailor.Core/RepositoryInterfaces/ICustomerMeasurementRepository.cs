using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ICustomerMeasurementRepository
    {
        Task<int?> InsertAsync(entity.CustomerMeasurementEntity entityToInsert);
        Task<int?> InsertAsync(int customerId, IEnumerable<entity.CustomerMeasurementEntity> entityToInsert);
        Task<entity.CustomerMeasurementEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.CustomerMeasurementEntity>> GetAllAsync();
        Task<IEnumerable<entity.CustomerMeasurementEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.CustomerMeasurementEntity entityToUpdate);
        Task<bool> UpdateAsync(int customerId, IEnumerable<entity.CustomerMeasurementEntity> entityToUpdate);
        Task<bool> InsertOrUpdateAsync(int customerId, IEnumerable<entity.TailorOrderMeasurementEntity> entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
