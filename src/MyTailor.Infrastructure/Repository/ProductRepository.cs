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
    public class ProductRepository :RepositoryBase, IProductRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public ProductRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.ProductEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.ProductEntity>(new entity.ProductEntity { ProductId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.ProductEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.ProductEntity>();
            }
        }

        public async Task<IEnumerable<entity.ProductEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.ProductEntity>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<entity.ProductEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId, string searchConditions = null, int countryId= 0)
        {
            try
            {
                var sql = @"WITH Data_CTE AS ( SELECT p.ProductId, p.ProductName, p.IsActive, p.ProductType, p.TailorIdentityUserId  FROM Product p INNER JOIN ProductCountry pc on p.ProductId = pc.ProductId AND pc.CountryId =@CountryId
                    WHERE (ProductType = 1 OR (ProductType = 2 AND TailorIdentityUserId = @TailorIdentityUserId) AND pc.CountryId =@CountryId)   ";
                var param = new DynamicParameters();
                if (!string.IsNullOrEmpty(searchConditions))
                {
                    sql += "AND ProductName LIKE @ProductName";
                    param.Add("@ProductName", '%' + searchConditions + '%');
                }
                sql += "), Count_CTE AS  (    SELECT COUNT(*) AS TotalRows FROM Data_CTE )  SELECT * FROM Data_CTE CROSS JOIN Count_CTE ORDER BY ProductName "
                       + " OFFSET(@PageNum - 1) * @PageSize ROWS"
                       + " FETCH NEXT @PageSize ROWS ONLY; ";
                param.Add("@PageNum", pageNumber);
                param.Add("@PageSize", rowsPerPage);
                param.Add("@TailorIdentityUserId", tailorIdentityUserId);
                param.Add("@CountryId", countryId);
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.ProductEntity>(sql, param);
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
        public async Task<int?> InsertAsync(entity.ProductEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    if(entityToInsert.ProductId>0 && entityToInsert.CountryId>0)
                    {
                        var sql = @" IF NOT EXISTS (SELECT * FROM ProductCountry WHERE CountryId = @CountryId AND ProductId =@ProductId) 
                                                   INSERT INTO ProductCountry(CountryId, ProductId) VALUES(@CountryId, @ProductId)";
                        await connection.ExecuteAsync(sql, new { CountryId = entityToInsert.CountryId, ProductId = entityToInsert.ProductId });
                    }
                    return entityToInsert.ProductId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.ProductEntity entityToUpdate)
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
        public async Task<bool> DeleteByIdAsync(int id, int countryId)
        {
            int affectedRows = 0;
            var sql = @" Update TailorOrder SET ProductId= NULL 
                        WHERE ProductId = @ProductId;  
                        Update TailorOrderItem SET ProductId= NULL 
                        WHERE ProductId = @ProductId ; 
                        DELETE FROM Product WHERE ProductId = @ProductId 

                        DELETE FROM ProductCountry
                        Where CountryId =@CountryId AND ProductId = @ProductId"; 
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    affectedRows = await connection.ExecuteAsync(sql, new { ProductId = id, CountryId = countryId });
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
    }
}
