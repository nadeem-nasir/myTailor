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
    class UserDeviceRepository :RepositoryBase, IUserDeviceRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public UserDeviceRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;

        }

        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.UserDeviceEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();

                return await connection.GetAsync<entity.UserDeviceEntity>(new entity.UserDeviceEntity { UserDeviceIdLocal = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.UserDeviceEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.UserDeviceEntity>();
            }
        }

        public async Task<IEnumerable<entity.UserDeviceEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.UserDeviceEntity>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //public async Task<IEnumerable<entity.UserDeviceEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int countryId = 1, string searchConditions = null)
        //{
        //    try
        //    {
        //        var sql = @" WITH Data_CTE AS ( SELECT * FROM City  WHERE CountryId = @CountryId  ";

        //        var param = new DynamicParameters();
        //        if (!string.IsNullOrEmpty(searchConditions))
        //        {
        //            sql += " AND  CityName LIKE @CityName";
        //            param.Add("@CityName", '%' + searchConditions + '%');
        //        }


        //        sql += "), Count_CTE AS  (    SELECT COUNT(*) AS TotalRows FROM Data_CTE )  SELECT * FROM Data_CTE CROSS JOIN Count_CTE ORDER BY CityName "
        //               + " OFFSET(@PageNum - 1) * @PageSize ROWS"
        //               + " FETCH NEXT @PageSize ROWS ONLY; ";

        //        param.Add("@PageNum", pageNumber);
        //        param.Add("@PageSize", rowsPerPage);
        //        param.Add("@CountryId", countryId);

        //        using (var connection = _dbConnectionFactory.CreateConnection())
        //        {
        //            connection.Open();
        //            return await connection.QueryAsync<entity.UserDeviceEntity>(sql, param);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        #endregion
        #region Insert 
        /// <summary>
        /// Insert new record 
        /// </summary>
        /// <param name="entityToInsert"></param>
        /// <returns></returns>
        public async Task<int?> InsertAsync(entity.UserDeviceEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    return entityToInsert.UserDeviceIdLocal;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.UserDeviceEntity entityToUpdate)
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
                    return await connection.DeleteAsync<entity.UserDeviceEntity>(new entity.UserDeviceEntity { UserDeviceIdLocal = id });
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
