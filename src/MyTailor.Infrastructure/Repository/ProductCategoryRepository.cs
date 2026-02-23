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
    public class ProductCategoryRepository : RepositoryBase, IProductCategoryRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public ProductCategoryRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.ProductCategoryEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.ProductCategoryEntity>(new entity.ProductCategoryEntity { ProductCategoryId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.ProductCategoryEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.ProductCategoryEntity>();
            }
        }

        public async Task<IEnumerable<entity.ProductCategoryEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.ProductCategoryEntity>(query, filters);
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
        public async Task<int?> InsertAsync(entity.ProductCategoryEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    return entityToInsert.ProductCategoryId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.ProductCategoryEntity entityToUpdate)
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
                    return await connection.DeleteAsync<entity.ProductCategoryEntity>(new entity.ProductCategoryEntity { ProductCategoryId = id });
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
