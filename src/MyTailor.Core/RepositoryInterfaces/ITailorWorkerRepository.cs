using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;
namespace MyTailor.Core.RepositoryInterfaces
{
    public interface  ITailorWorkerRepository
    {

        Task<int?> InsertAsync(entity.TailorWorkerEntity entityToInsert);
        Task<entity.TailorWorkerEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.TailorWorkerEntity>> GetAllAsync();
        Task<IEnumerable<entity.TailorWorkerEntity>> GetWhereAsync(string query, object filters);
        Task<IEnumerable<entity.TailorWorkerEntity>> GetWhereAsync(int tailorId);
        Task<bool> UpdateAsync(entity.TailorWorkerEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
