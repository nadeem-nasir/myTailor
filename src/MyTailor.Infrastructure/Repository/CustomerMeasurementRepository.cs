using MyTailor.Core.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Dapper.FastCrud;
using entity = MyTailor.Core.Entities;
using System.Linq;
namespace MyTailor.Infrastructure.Repository
{
    public class CustomerMeasurementRepository : RepositoryBase, ICustomerMeasurementRepository
    {

        private readonly IDbConnectionFactory _dbConnectionFactory;

        public CustomerMeasurementRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }


        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.CustomerMeasurementEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.CustomerMeasurementEntity>(new entity.CustomerMeasurementEntity { CustomerMeasurementId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.CustomerMeasurementEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.CustomerMeasurementEntity>();
            }
        }

        public async Task<IEnumerable<entity.CustomerMeasurementEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.CustomerMeasurementEntity>(query, filters);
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
        public async Task<int?> InsertAsync(entity.CustomerMeasurementEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    return entityToInsert.CustomerMeasurementId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(int customerId, IEnumerable<entity.CustomerMeasurementEntity> entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        foreach (var entity in entityToInsert)
                        {
                            entity.CustomerId = customerId;
                            await connection.InsertAsync(entity, st => st.AttachToTransaction(transaction));
                        }
                        transaction.Commit();
                        return entityToInsert.FirstOrDefault().CustomerMeasurementId;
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
        public async Task<bool> UpdateAsync(entity.CustomerMeasurementEntity entityToUpdate)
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

        public async Task<bool> InsertOrUpdateAsync(int customerId, IEnumerable<entity.TailorOrderMeasurementEntity> entityToUpdate)
        {
            var sql = @"   MERGE INTO CustomerMeasurement as Target
                          using (select  @MeasurementTypeId as MeasurementTypeId,@CustomerId as CustomerId ) as Source
                          on(Target.MeasurementTypeId = Source.MeasurementTypeId AND Target.CustomerId  =  Source.CustomerId  )
                          when matched then
                          UPDATE SET MeasurementTypeValue = @MeasurementTypeValue
                          when not matched by Target then
                          INSERT (CustomerId, MeasurementTypeId, MeasurementTypeValue) VALUES (@CustomerId, @MeasurementTypeId, @MeasurementTypeValue); ";
            try
            {
                int affectedRows = 0;
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        foreach (var entity in entityToUpdate)
                        {
                            affectedRows = await connection.ExecuteAsync(sql,
                               new
                               {
                                   MeasurementTypeId = entity.MeasurementTypeId,
                                   CustomerId = customerId,
                                   MeasurementTypeValue = entity.MeasurementTypeValue
                               }, transaction);
                        }
                        transaction.Commit();
                        if (affectedRows > 0)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> UpdateAsync(int customerId, IEnumerable<entity.CustomerMeasurementEntity> entityToUpdate)
        {
            var sql = @"   MERGE INTO CustomerMeasurement as Target
                          using (select @CustomerMeasurementId as CustomerMeasurementId, @MeasurementTypeId as MeasurementTypeId,@CustomerId as CustomerId ) as Source
                          on(Target.CustomerMeasurementId = Source.CustomerMeasurementId AND Target.CustomerId  =  Source.CustomerId  )
                          when matched then
                          UPDATE SET MeasurementTypeId = @MeasurementTypeId, MeasurementTypeValue = @MeasurementTypeValue
                          when not matched by Target then
                          INSERT (CustomerId, MeasurementTypeId, MeasurementTypeValue) VALUES (@CustomerId, @MeasurementTypeId, @MeasurementTypeValue); ";
            try
            {
                int affectedRows = 0;
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        foreach (var entity in entityToUpdate)
                        {
                            affectedRows = await connection.ExecuteAsync(sql,
                               new
                               {
                                   MeasurementTypeId = entity.MeasurementTypeId,
                                   CustomerId = entity.CustomerId > 0 ? entity.CustomerId : customerId,
                                   MeasurementTypeValue = entity.MeasurementTypeValue,
                                   CustomerMeasurementId = entity.CustomerMeasurementId
                               }, transaction);
                        }
                        transaction.Commit();
                        if (affectedRows > 0)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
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
                    return await connection.DeleteAsync<entity.CustomerMeasurementEntity>(new entity.CustomerMeasurementEntity { CustomerMeasurementId = id });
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
