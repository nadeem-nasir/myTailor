using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ITailorOrderRepository
    {
        Task<int?> InsertAsync(entity.TailorOrderEntity entityToInsert);
        Task<entity.TailorOrderEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.TailorOrderEntity>> GetByOrderStatusId(int tailorIdentityUserId, int orderStatusId, int pageNumber, int rowsPerPage, string searchConditions = null);
        //Task<IEnumerable<entity.TailorOrderEntity>> GetByOrderStatusId(int tailorIdentityUserId, int orderStatusId);
        Task<IEnumerable<entity.TailorOrderEntity>> GetAllAsync();
        Task<IEnumerable<entity.TailorOrderEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.TailorOrderEntity entityToUpdate);
        Task<bool> UpdatePartialAsync(entity.TailorOrderEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
        #region search
        Task<IEnumerable<entity.TailorOrderEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId, string searchConditions = null);
        Task<IEnumerable<entity.TailorOrderEntity>> GetDetailPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId, string searchConditions = null);
        Task<bool> DeleteByCustomerIdAsync(int customerId);
        #endregion
    }
}
