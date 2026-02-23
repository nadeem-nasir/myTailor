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
    public class TailorOrderItemRepository :RepositoryBase, ITailorOrderItemRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public TailorOrderItemRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }


        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.TailorOrderItemEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.TailorOrderItemEntity>(new entity.TailorOrderItemEntity { OrderItemId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.TailorOrderItemEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.TailorOrderItemEntity>();
            }
        }

        public async Task<IEnumerable<entity.TailorOrderItemEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.TailorOrderItemEntity>(query, filters);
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
        public async Task<int?> InsertAsync(entity.TailorOrderItemEntity entityToInsert)
        {
            try
            {
                var sql = @"INSERT INTO TailorOrderItemMeasurement (MeasurementTypeId, OrderItemId, MeasurementTypeValue, OrderId) Values(@MeasurementTypeId,@OrderItemId, @MeasurementTypeValue, @OrderId) ;";
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {                   
                         await connection.InsertAsync(entityToInsert, st=> st.AttachToTransaction(transaction));
                        //return entityToInsert.OrderItemId;
                        foreach (var orderItemMeasurementToInsert in entityToInsert.TailorOrderItemMeasurements)
                        {
                            orderItemMeasurementToInsert.OrderId = entityToInsert.OrderId;
                            orderItemMeasurementToInsert.OrderItemId = entityToInsert.OrderItemId;
                            await connection.ExecuteAsync(sql, new
                            {
                                OrderItemId = orderItemMeasurementToInsert.OrderItemId,
                                OrderItemIdMeasurement = orderItemMeasurementToInsert.OrderItemIdMeasurement,
                                MeasurementTypeId = orderItemMeasurementToInsert.MeasurementTypeId,
                                MeasurementTypeValue = orderItemMeasurementToInsert.MeasurementTypeValue,
                                OrderId = orderItemMeasurementToInsert.OrderId,
                            }, transaction: transaction);
                        }
                        transaction.Commit();
                        return entityToInsert.OrderItemId;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.TailorOrderItemEntity entityToUpdate)
        {
            try
            {
                bool affectedRows = false;
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {                     
                        affectedRows =  await connection.UpdateAsync(entityToUpdate, st => st.AttachToTransaction(transaction));
                        foreach (var measurements in entityToUpdate.TailorOrderItemMeasurements)
                        {
                            affectedRows = await connection.UpdateAsync(measurements, st => st.AttachToTransaction(transaction));
                        }                      
                        transaction.Commit();
                    }
                }
                return affectedRows;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Delete 
        public async Task<bool> DeleteByIdAsync(int orderItemId)
        {
            try
            {
                var sql = @" DELETE FROM [dbo].[TailorOrderItemMeasurement]   WHERE OrderItemId = @OrderItemId ;
                             DELETE FROM [dbo].[TailorOrderItem] WHERE OrderItemId = @OrderItemId ";
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        var affectedRows = await connection.ExecuteAsync(sql, new { OrderItemId = orderItemId }, transaction: transaction);
                        transaction.Commit();
                        if (affectedRows > 0)
                        {
                            return true;
                        }
                        return false;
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
