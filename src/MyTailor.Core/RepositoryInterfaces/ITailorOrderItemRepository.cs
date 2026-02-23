using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;
namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ITailorOrderItemRepository
    {
        Task<int?> InsertAsync(entity.TailorOrderItemEntity entityToInsert);
        Task<entity.TailorOrderItemEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.TailorOrderItemEntity>> GetAllAsync();
        Task<IEnumerable<entity.TailorOrderItemEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.TailorOrderItemEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int orderItemId);
    }
}
