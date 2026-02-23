using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;
namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ICustomerRepository
    {
        Task<int?> InsertAsync(entity.CustomerEntity entityToInsert, int tailorIdentityUserId);
        Task<entity.CustomerEntity> GetCustomerWithMeasurementAsync(int customerId);
        Task<entity.CustomerEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.CustomerEntity>> GetAllAsync();
        Task<IEnumerable<entity.CustomerEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.CustomerEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
        Task<IEnumerable<entity.CustomerEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId , string searchConditions = null);
        Task<IEnumerable<entity.CustomerMeasurementEntity>> GetCustomerMeasurementAsync(int customerId);
        Task<bool>  UpdateCreatedDateTimeAsync(int customerId, DateTime createdDateTime);
    }
}
