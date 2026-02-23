using MyTailor.Core.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Dapper.FastCrud;
using entity = MyTailor.Core.Entities;
using System.Data;

namespace MyTailor.Infrastructure.Repository
{
    public class TailorBusinessInfoRepository : RepositoryBase, ITailorBusinessInfoRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public TailorBusinessInfoRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }


        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.TailorBusinessInfoEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.TailorBusinessInfoEntity>(new entity.TailorBusinessInfoEntity { IdentityUserId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.TailorBusinessInfoEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.TailorBusinessInfoEntity>();
            }
        }

        public async Task<IEnumerable<entity.TailorBusinessInfoEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.TailorBusinessInfoEntity>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<entity.TailorBusinessInfoEntity>> GetByNearLocationsAsync(int pageNumber, int rowsPerPage, double latitude, double longitude, int distanceInKilometers = 2)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@latitude", latitude);
                param.Add("@longtitude", longitude);
                param.Add("@distanceInKilometers", distanceInKilometers);

                param.Add("@pageNum", pageNumber);
                param.Add("@pageSize", rowsPerPage);
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.TailorBusinessInfoEntity>("spGetTailorsByNearLocations", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<entity.TailorBusinessInfoEntity>> GetByNearLocationsAsync(int pageNumber, int rowsPerPage, string cityName = "lahore")
        {
            try
            {
                var sql = @"WITH Data_CTE AS ( SELECT * FROM TailorBusinessInfo  ";
                var param = new DynamicParameters();
                if (!string.IsNullOrEmpty(cityName))
                {
                    sql += "WHERE FirstName LIKE @FirstName";
                    param.Add("@FirstName", '%' + cityName + '%');
                }

                sql += "), Count_CTE AS  (    SELECT COUNT(*) AS TotalRows FROM Data_CTE )  SELECT * FROM Data_CTE CROSS JOIN Count_CTE ORDER BY FirstName "
                       + " OFFSET(@PageNum - 1) * @PageSize ROWS"
                       + " FETCH NEXT @PageSize ROWS ONLY; ";
                param.Add("@PageNum", pageNumber);
                param.Add("@PageSize", rowsPerPage);
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.TailorBusinessInfoEntity>(sql, param);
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
        public async Task<int?> InsertAsync(entity.TailorBusinessInfoEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    return entityToInsert.IdentityUserId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.TailorBusinessInfoEntity entityToUpdate)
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
                    return await connection.DeleteAsync<entity.TailorBusinessInfoEntity>(new entity.TailorBusinessInfoEntity { IdentityUserId = id });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> UpdateTailorLocationAsync(int identityUserId, double latitude, double longitude)
        {
            try
            {
                var sql = @" UPDATE TailorBusinessInfo SET Latitude =@Latitude , Longitude= @Longitude
                            Where IdentityUserId = @IdentityUserId ";

                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    var affectedRows = await connection.ExecuteAsync(sql, new
                    {
                        IdentityUserId = identityUserId,
                        Latitude = latitude,
                        Longitude = longitude
                    });
                    if (affectedRows <= 0)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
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
