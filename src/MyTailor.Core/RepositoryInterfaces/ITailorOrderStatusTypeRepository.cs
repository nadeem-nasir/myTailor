using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
   public  interface ITailorOrderStatusTypeRepository
    {
        Task<int?> InsertAsync(entity.TailorOrderStatusTypeEntity entityToInsert);
        Task<entity.TailorOrderStatusTypeEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.TailorOrderStatusTypeEntity>> GetAllAsync();
        Task<IEnumerable<entity.TailorOrderStatusTypeEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.TailorOrderStatusTypeEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
