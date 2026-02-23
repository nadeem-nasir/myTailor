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
    public class TailorOrderMeasurementRepository : RepositoryBase, ITailorOrderMeasurementRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public TailorOrderMeasurementRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        #region Get and Find 
        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.TailorOrderMeasurementEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.TailorOrderMeasurementEntity>(new entity.TailorOrderMeasurementEntity { OrderMeasurementId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.TailorOrderMeasurementEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.TailorOrderMeasurementEntity>();
            }
        }

        public async Task<IEnumerable<entity.TailorOrderMeasurementEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.TailorOrderMeasurementEntity>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<entity.TailorOrderMeasurementEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int countryId = 1, string searchConditions = null)
        {
            throw new NotImplementedException();
            //try
            //{
            //    var sql = @" WITH Data_CTE AS ( SELECT * FROM TailorOrderMeasurement  WHERE CountryId = @CountryId  ";

            //    var param = new DynamicParameters();
            //    if (!string.IsNullOrEmpty(searchConditions))
            //    {
            //        sql += " AND  TailorOrderMeasurementName LIKE @TailorOrderMeasurementName";
            //        param.Add("@TailorOrderMeasurementName", '%' + searchConditions + '%');
            //    }


            //    sql += "), Count_CTE AS  (    SELECT COUNT(*) AS TotalRows FROM Data_CTE )  SELECT * FROM Data_CTE CROSS JOIN Count_CTE ORDER BY TailorOrderMeasurementName "
            //           + " OFFSET(@PageNum - 1) * @PageSize ROWS"
            //           + " FETCH NEXT @PageSize ROWS ONLY; ";

            //    param.Add("@PageNum", pageNumber);
            //    param.Add("@PageSize", rowsPerPage);
            //    param.Add("@CountryId", countryId);

            //    using (var connection = _dbConnectionFactory.CreateConnection())
            //    {
            //        connection.Open();
            //        return await connection.QueryAsync<entity.TailorOrderMeasurementEntity>(sql, param);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.TailorOrderMeasurementEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    return entityToInsert.OrderMeasurementId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.TailorOrderMeasurementEntity entityToUpdate)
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

        public async Task<bool> UpdateAsync(int orderId, IEnumerable<entity.TailorOrderMeasurementEntity> entityToUpdate)
        {
            try
            {
                int affectedRows = 0;
                var sql = @"UPDATE TailorOrderMeasurement SET MeasurementTypeValue = @MeasurementTypeValue
                            WHERE OrderMeasurementId = @OrderMeasurementId AND OrderId = @OrderId";
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    foreach (var entity in entityToUpdate)
                    {
                        affectedRows = await connection.ExecuteAsync(sql, new
                        {
                            OrderMeasurementId = entity.OrderMeasurementId,
                            MeasurementTypeValue = entity.MeasurementTypeValue,
                            OrderId = orderId
                        });
                    }
                }
                if (affectedRows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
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
                    return await connection.DeleteAsync<entity.TailorOrderMeasurementEntity>(new entity.TailorOrderMeasurementEntity { OrderMeasurementId = id });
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
