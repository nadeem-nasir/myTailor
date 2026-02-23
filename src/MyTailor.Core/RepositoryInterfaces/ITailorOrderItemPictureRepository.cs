using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
   public  interface ITailorOrderItemPictureRepository
    {
        Task<int?> InsertAsync(entity.TailorOrderItemPictureEntity entityToInsert);
        Task<entity.TailorOrderItemPictureEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.TailorOrderItemPictureEntity>> GetAllAsync();
        Task<IEnumerable<entity.TailorOrderItemPictureEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.TailorOrderItemPictureEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
