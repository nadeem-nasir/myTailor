using MyTailor.Core.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Dapper.FastCrud;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Infrastructure.Repository
{
    public class MeasurementTypeRepository: RepositoryBase, IMeasurementTypeRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public MeasurementTypeRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.MeasurementTypeEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.MeasurementTypeEntity>(new entity.MeasurementTypeEntity { MeasurementTypeId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.MeasurementTypeEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.MeasurementTypeEntity>();
            }
        }

        public async Task<IEnumerable<entity.MeasurementTypeEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.MeasurementTypeEntity>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<entity.MeasurementTypeEntity>> GetMeasurementTypeByCategoryIdAsync(int measurementTypeCategory)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.MeasurementTypeEntity>("SELECT * FROM MeasurementType WHERE MeasurementTypeCategory =@MeasurementTypeCategory", new { MeasurementTypeCategory = measurementTypeCategory });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //MeasurementTypeCategory

        public async Task<IEnumerable<entity.MeasurementTypeEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId, string searchConditions = null)
        {
            try
            {
                var sql = @"WITH Data_CTE AS ( SELECT * FROM MeasurementType  WHERE (MeasurementTypeCategory = 1 OR (MeasurementTypeCategory = 2 AND TailorIdentityUserId = @TailorIdentityUserId)) ";
                var param = new DynamicParameters();

                if (!string.IsNullOrEmpty(searchConditions))
                {
                    sql += " AND  MeasurementTypeName LIKE @MeasurementTypeName";
                    param.Add("@MeasurementTypeName", '%' + searchConditions + '%');
                }

                sql += "), Count_CTE AS  (    SELECT COUNT(*) AS TotalRows FROM Data_CTE )  SELECT * FROM Data_CTE CROSS JOIN Count_CTE ORDER BY MeasurementTypeName "
                       + " OFFSET(@PageNum - 1) * @PageSize ROWS"
                       + " FETCH NEXT @PageSize ROWS ONLY; ";

                param.Add("@PageNum", pageNumber);
                param.Add("@PageSize", rowsPerPage);
                param.Add("@TailorIdentityUserId", tailorIdentityUserId);
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.MeasurementTypeEntity>(sql, param);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.MeasurementTypeEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    return entityToInsert.MeasurementTypeId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.MeasurementTypeEntity entityToUpdate)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.UpdateAsync(entityToUpdate);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Delete 
        public async Task<bool> DeleteByIdAsync(int id)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.DeleteAsync<entity.MeasurementTypeEntity>(new entity.MeasurementTypeEntity { MeasurementTypeId = id });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
