using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Dapper.FastCrud;
using MyTailor.Core.RepositoryInterfaces;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Infrastructure.Repository
{
    public class TailorOrderStatusTypeRepository: RepositoryBase, ITailorOrderStatusTypeRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public TailorOrderStatusTypeRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.TailorOrderStatusTypeEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.TailorOrderStatusTypeEntity>(new entity.TailorOrderStatusTypeEntity {  OrderStatusTypeId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.TailorOrderStatusTypeEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.TailorOrderStatusTypeEntity>();
            }
        }

        public async Task<IEnumerable<entity.TailorOrderStatusTypeEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.TailorOrderStatusTypeEntity>(query, filters);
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
        public async Task<int?> InsertAsync(entity.TailorOrderStatusTypeEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    return entityToInsert.OrderStatusTypeId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.TailorOrderStatusTypeEntity entityToUpdate)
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
                    return await connection.DeleteAsync<entity.TailorOrderStatusTypeEntity>(new entity.TailorOrderStatusTypeEntity { OrderStatusTypeId = id });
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
