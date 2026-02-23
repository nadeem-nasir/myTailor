using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface ICustomerFamilyMemberRepository
    {

        Task<int?> InsertAsync(entity.CustomerFamilyMemberEntity entityToInsert);
        Task<entity.CustomerFamilyMemberEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.CustomerFamilyMemberEntity>> GetAllAsync();
        Task<IEnumerable<entity.CustomerFamilyMemberEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.CustomerFamilyMemberEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
    }
}
