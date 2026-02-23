using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IUserDeviceRepository
    {
        Task<entity.UserDeviceEntity> GetByIdAsync(int id);
        //Task<IEnumerable<entity.UserDeviceEntity>> GetWhereAsync(object filters);
        Task<IEnumerable<entity.UserDeviceEntity>> GetAllAsync();
        Task<int?> InsertAsync(entity.UserDeviceEntity entityToInsert);
        Task<bool> UpdateAsync(entity.UserDeviceEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
        Task<IEnumerable<entity.UserDeviceEntity>> GetWhereAsync(string query, object filters);

       // Task<IEnumerable<entity.UserDeviceEntity>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
    }
}
