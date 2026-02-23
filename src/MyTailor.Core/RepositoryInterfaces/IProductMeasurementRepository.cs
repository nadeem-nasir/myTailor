using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using entity = MyTailor.Core.Entities;


namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IProductMeasurementRepository
    {
        Task<int?> InsertAsync(entity.ProductMeasurementEntity entityToInsert);
        Task<int?> InsertAsync(List<entity.ProductMeasurementEntity> entityToInsert);
        Task<entity.ProductMeasurementEntity> GetByIdAsync(int id);
        Task<IEnumerable<entity.ProductMeasurementEntity>> GetByProductIdAsync(int productId);
        Task<IEnumerable<entity.ProductMeasurementEntity>> GetAllAsync();
        Task<IEnumerable<entity.ProductMeasurementEntity>> GetWhereAsync(string query, object filters);
        Task<bool> UpdateAsync(entity.ProductMeasurementEntity entityToUpdate);
        Task<bool> UpdateAsync(List<entity.ProductMeasurementEntity> entityToUpdate);
        Task<bool> DeleteByIdAsync(int productId, int measurementTypeId);
        Task<entity.ProductMeasurementViewModel> GetProductMeasurementAsync(int productId);
        Task<int?> InsertOrUpdateAsync(List<entity.ProductMeasurementEntity> entityToInsert);
    }
}
