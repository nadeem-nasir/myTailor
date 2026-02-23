using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IUserExtraInfoRepository
    {
        Task<int?> InsertAsync(entity.UserExtraInfoEntity entityToInsert);
        Task<entity.UserExtraInfoEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.UserExtraInfoEntity>> GetAllAsync();
        Task<IEnumerable<entity.UserExtraInfoEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.UserExtraInfoEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);

    }
}
