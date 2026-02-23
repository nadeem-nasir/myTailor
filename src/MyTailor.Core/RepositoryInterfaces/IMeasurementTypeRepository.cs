using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IMeasurementTypeRepository
    {

        Task<int?> InsertAsync(entity.MeasurementTypeEntity entityToInsert);
        Task<entity.MeasurementTypeEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.MeasurementTypeEntity>> GetAllAsync();
        Task<IEnumerable<entity.MeasurementTypeEntity>> GetWhereAsync(string query, object filters);
        Task<IEnumerable<entity.MeasurementTypeEntity>> GetMeasurementTypeByCategoryIdAsync(int measurementTypeCategory);
        Task<bool> UpdateAsync(entity.MeasurementTypeEntity entityToUpdate);
        Task<bool> DeleteByIdAsync(int id);
        Task<IEnumerable<entity.MeasurementTypeEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId, string searchConditions = null);
    }
}
