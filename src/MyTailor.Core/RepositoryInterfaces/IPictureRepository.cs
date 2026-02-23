using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;
namespace MyTailor.Core.RepositoryInterfaces
{
   public interface IPictureRepository
    {
        Task<int?> InsertAsync(entity.PictureEntity entityToInsert);
        Task<entity.PictureEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.PictureEntity>> GetAllAsync();
        Task<IEnumerable<entity.PictureEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.PictureEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
