using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ICustomerTailorRepository
    {
        Task<int?> InsertAsync(entity.CustomerTailorEntity entityToInsert);
        Task<entity.CustomerTailorEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.CustomerTailorEntity>> GetAllAsync();
        Task<IEnumerable<entity.CustomerTailorEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.CustomerTailorEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
