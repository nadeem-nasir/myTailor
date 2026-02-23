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
    public class TailorWorkerRepository : RepositoryBase, ITailorWorkerRepository
    { 
            private readonly IDbConnectionFactory _dbConnectionFactory;

            public TailorWorkerRepository(SqlConnectionFactory dbConnectionFactory)
            {
                _dbConnectionFactory = dbConnectionFactory;
            }


            #region Get and Find 

            /// <summary>
            /// get by Id 
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public async Task<entity.TailorWorkerEntity> GetByIdAsync(int id)
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.GetAsync<entity.TailorWorkerEntity>(new entity.TailorWorkerEntity {  WorkerIdentityUserId = id });
                }
            }

        public async Task<IEnumerable<entity.TailorWorkerEntity>> GetWhereAsync(int tailorId)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.TailorWorkerEntity>("SELECT * FROM TailorWorker WHERE TailorIdentityUserId = @TailorIdentityUserId ", new { TailorIdentityUserId = tailorId });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.TailorWorkerEntity>> GetAllAsync()
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.FindAsync<entity.TailorWorkerEntity>();
                }
            }

            public async Task<IEnumerable<entity.TailorWorkerEntity>> GetWhereAsync(string query, object filters)
            {
                try
                {
                    using (var connection = _dbConnectionFactory.CreateConnection())
                    {
                        connection.Open();
                        return await connection.QueryAsync<entity.TailorWorkerEntity>(query, filters);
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
            public async Task<int?> InsertAsync(entity.TailorWorkerEntity entityToInsert)
            {
                try
                {
                    using (var connection = _dbConnectionFactory.CreateConnection())
                    {
                        connection.Open();
                        await connection.InsertAsync(entityToInsert);
                        return entityToInsert.WorkerIdentityUserId;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            #endregion
            #region update 
            public async Task<bool> UpdateAsync(entity.TailorWorkerEntity entityToUpdate)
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
                        return await connection.DeleteAsync<entity.TailorWorkerEntity>(new entity.TailorWorkerEntity { WorkerIdentityUserId = id });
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
