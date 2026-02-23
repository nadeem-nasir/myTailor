using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IUserPurchaseHistoryRepository
    {
        Task<int?> InsertAsync(entity.UserPurchaseHistoryEntity entityToInsert);
        Task<entity.UserPurchaseHistoryEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.UserPurchaseHistoryEntity>> GetAllAsync();
        Task<IEnumerable<entity.UserPurchaseHistoryEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.UserPurchaseHistoryEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
        //Task<IEnumerable<entity.UserPurchaseHistoryEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int countryId = 1, string searchConditions = null);
    }
}
