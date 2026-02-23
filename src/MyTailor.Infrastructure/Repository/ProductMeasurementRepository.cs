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
    public class ProductMeasurementRepository : RepositoryBase, IProductMeasurementRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public ProductMeasurementRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }
        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.ProductMeasurementEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.GetAsync<entity.ProductMeasurementEntity>(new entity.ProductMeasurementEntity { ProductId = id });
            }
        }

        public async Task<IEnumerable<entity.ProductMeasurementEntity>> GetByProductIdAsync(int productId)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.QueryAsync<entity.ProductMeasurementEntity>("SELECT * FROM ProductMeasurement WHERE ProductId = @ProductId", new { ProductId = productId });
            }
        }

        /// <summary>
        /// get all  
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.ProductMeasurementEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.ProductMeasurementEntity>();
            }
        }

        public async Task<IEnumerable<entity.ProductMeasurementEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.ProductMeasurementEntity>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<entity.ProductMeasurementViewModel> GetProductMeasurementAsync(int productId)
        {
            var sql = @"SELECT  p.*, p.ProductId as 'spliton1' , mt.*  FROM 
                          ProductMeasurement pm
                          INNER JOIN Product p on pm.ProductId = p.ProductId
                          INNER JOIN MeasurementType mt on pm.MeasurementTypeId = mt.MeasurementTypeId 
                          WHERE p.ProductId =@ProductId 
                          Order by pm.SortById ASC, pm.ProductId  ";

            var param = new DynamicParameters();
            param.Add("@ProductId", productId);
            var productMeasurementViewEntityDictionary = new Dictionary<int, entity.ProductMeasurementViewModel>();
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    var result = await connection.QueryAsync<entity.ProductMeasurementViewModel, entity.ProductMeasurementDetailViewModel, entity.ProductMeasurementViewModel>(sql, (p, c) =>
                    {
                        entity.ProductMeasurementViewModel productMeasurementViewEntityEntry = null;
                        if (!productMeasurementViewEntityDictionary.TryGetValue(p.ProductId, out productMeasurementViewEntityEntry))
                        {
                            productMeasurementViewEntityEntry = p;
                            productMeasurementViewEntityEntry.ProductMeasurement = new List<entity.ProductMeasurementDetailViewModel>();
                            productMeasurementViewEntityDictionary.Add(productMeasurementViewEntityEntry.ProductId, productMeasurementViewEntityEntry);
                        }
                        if (!productMeasurementViewEntityEntry.ProductMeasurement.Any(cc => cc.MeasurementTypeId == c.MeasurementTypeId))
                        {
                            productMeasurementViewEntityEntry.ProductMeasurement.Add(c);
                        }
                        return productMeasurementViewEntityEntry;
                    }, param, splitOn: "spliton1");
                    return result.Distinct().FirstOrDefault();                 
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
        public async Task<int?> InsertAsync(entity.ProductMeasurementEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    return entityToInsert.ProductId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(List<entity.ProductMeasurementEntity> entityToInsert)
        {
            var sql = @" IF NOT EXISTS (SELECT ProductId,MeasurementTypeId FROM ProductMeasurement WHERE ProductId =@ProductId AND MeasurementTypeId=@MeasurementTypeId) INSERT INTO ProductMeasurement(ProductId,MeasurementTypeId) VALUES (@ProductId,@MeasurementTypeId)";
            int affectedRows = 0;
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        //foreach (var entity in entityToInsert)
                        //{
                            affectedRows +=  await connection.ExecuteAsync(sql, entityToInsert, transaction);
                        //}                     
                        transaction.Commit();
                        //heack
                        if(affectedRows<= 0)
                        {
                            affectedRows = 1;
                        }
                        return affectedRows;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertOrUpdateAsync(List<entity.ProductMeasurementEntity> entityToInsert)
        {
            var sql = @" IF NOT EXISTS (SELECT ProductId,MeasurementTypeId FROM ProductMeasurement WHERE ProductId =@ProductId AND MeasurementTypeId=@MeasurementTypeId) INSERT INTO ProductMeasurement(ProductId,MeasurementTypeId) VALUES (@ProductId,@MeasurementTypeId)";

            var sql2 = @"DELETE FROM ProductMeasurement  WHERE ProductId =@ProductId AND MeasurementTypeId NOT IN @idToDELETE ";

            int affectedRows = 0;
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {                     
                        affectedRows += await connection.ExecuteAsync(sql, entityToInsert, transaction);
                        affectedRows += await connection.ExecuteAsync(sql2, new { ProductId = entityToInsert.FirstOrDefault().ProductId, idToDELETE = entityToInsert.Select(m=> m.MeasurementTypeId).ToList() }, transaction);
                        transaction.Commit();
                        ////heack
                        if (affectedRows <= 0)
                        {
                            affectedRows = 1;
                        }
                        return affectedRows;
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
            public async Task<bool> UpdateAsync(entity.ProductMeasurementEntity entityToUpdate)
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityToUpdate"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(List<entity.ProductMeasurementEntity> entityToUpdate)
        {
            try
            {
                //TODO: with merge query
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
        public async Task<bool> DeleteByIdAsync(int productId, int measurementTypeId)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    var result =  await connection.ExecuteAsync("DELETE FROM ProductMeasurement WHERE ProductId @ProductId AND MeasurementTypeId =@MeasurementTypeId", new { ProductId = productId, MeasurementTypeId= measurementTypeId });
                    if (result > 0)
                    {
                        return true;
                    }
                    else
                    {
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

//https://mikhail.io/2016/04/t-sql-merge-statement-is-underrated/

/* 
 MERGE INTO ProductMeasurement as Target
                      using (select @ProductId ,  @MeasurementTypeId ) as Source( ProductId,MeasurementTypeId)
                      on(Target.MeasurementTypeId = Source.MeasurementTypeId AND Target.ProductId  =  Source.ProductId  )

                      when not matched by Target then
                      INSERT (ProductId, MeasurementTypeId) 
                      VALUES (@ProductId, @MeasurementTypeId)
                      WHEN NOT MATCHED BY SOURCE AND Target.MeasurementTypeId = @MeasurementTypeId AND Target.ProductId  =  @ProductId Then 
                      Delete
 */
