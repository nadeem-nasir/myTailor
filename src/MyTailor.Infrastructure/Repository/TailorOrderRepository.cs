using MyTailor.Core.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Dapper.FastCrud;
using entity = MyTailor.Core.Entities;
using System.Linq;
using Newtonsoft.Json;

namespace MyTailor.Infrastructure.Repository
{
    public class TailorOrderRepository : RepositoryBase, ITailorOrderRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        public TailorOrderRepository(SqlConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }
        #region Get and Find 
        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.TailorOrderEntity> GetByIdAsync(int id)
        {
            var sql = @"SELECT
                                 o.*,   
								 (SELECT tom.*, mt.MeasurementTypeName FROM    TailorOrderMeasurement tom
                                INNER JOIN[dbo].[MeasurementType] mt on tom.MeasurementTypeId = mt.MeasurementTypeId
                                where  tom.OrderId = o.OrderId FOR JSON PATH) AS TailorOrderMeasurementJSON,
                                o.OrderId as spliton1,  
                                c.*, c.CustomerId as spliton2,                                                                   
                                ot.*, ot.OrderStatusTypeId as spliton3, 
                                p.*, p.ProductId as spliton4
                                FROM[dbo].[TailorOrder]  o
                                INNER JOIN[dbo].[Customer] c on o.CustomerId = c.CustomerId
                                INNER JOIN[dbo].[TailorOrderStatusType] ot on o.OrderStatus = ot.OrderStatusTypeId
                                LEFT JOIN[dbo].[Product] p on o.ProductId = p.ProductId
                                WHERE o.OrderId = @OrderId
                                ORDER BY o.CreatedDateTime DESC ";

            var param = new DynamicParameters();
            param.Add("@OrderId", id);
            var orderEntityDictionary = new Dictionary<int, entity.TailorOrderEntity>();
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                //Multi map. also map customer info...
                var result = await connection.QueryAsync<entity.TailorOrderEntity, entity.CustomerEntity
                        , entity.TailorOrderStatusTypeEntity, entity.ProductEntity, entity.TailorOrderEntity>(sql, (o, c, ot, p) =>
                        {
                            entity.TailorOrderEntity orderEntityEntry = null;
                            if (!orderEntityDictionary.TryGetValue(o.OrderId, out orderEntityEntry))
                            {
                                orderEntityEntry = o;
                                orderEntityEntry.CustomerInfo = c;
                                orderEntityEntry.OrderStatusInfo = ot;
                                orderEntityEntry.ProductInfo = p;
                                orderEntityEntry.ProductMeasurement = new List<entity.TailorOrderMeasurementEntity>();
                                orderEntityDictionary.Add(orderEntityEntry.OrderId, orderEntityEntry);
                            }
                            //One to many mapping is done with the help  of sql json 
                            if (!string.IsNullOrEmpty(orderEntityEntry?.TailorOrderMeasurementJSON))
                            {
                                orderEntityEntry.ProductMeasurement = JsonConvert.DeserializeObject<List<entity.TailorOrderMeasurementEntity>>(orderEntityEntry.TailorOrderMeasurementJSON);
                            }
                            //tom.MeasurementTypeName = mt.MeasurementTypeName;
                            //orderEntityEntry.TailorOrderMeasurement.Add(tom);
                            return orderEntityEntry;
                        }, param, splitOn: "spliton1,spliton2,spliton3");
                return result.Distinct().FirstOrDefault();

            }
        }


        public async Task<IEnumerable<entity.TailorOrderEntity>> GetByOrderStatusId(int tailorIdentityUserId, int orderStatusId, int pageNumber, int rowsPerPage, string searchConditions = null)
        {
            string whereSql1 = "   ";
            string whereSql2 = "   ";

            var sql = @"SELECT
                                 o.*,  TotalRows , 
								 (SELECT tom.*, mt.MeasurementTypeName FROM    TailorOrderMeasurement tom
                                INNER JOIN[dbo].[MeasurementType] mt on tom.MeasurementTypeId = mt.MeasurementTypeId
                                where  tom.OrderId = o.OrderId FOR JSON PATH) AS TailorOrderMeasurementJSON,
                                o.OrderId as spliton1,  
                                c.*, c.CustomerId as spliton2,                                                                   
                                ot.*, ot.OrderStatusTypeId as spliton3, 
                                p.*, p.ProductId as spliton4
                                FROM[dbo].[TailorOrder]  o
                                INNER JOIN[dbo].[Customer] c on o.CustomerId = c.CustomerId
                                INNER JOIN[dbo].[TailorOrderStatusType] ot on o.OrderStatus = ot.OrderStatusTypeId
                                LEFT JOIN[dbo].[Product] p on o.ProductId = p.ProductId
                                CROSS APPLY(SELECT COUNT(*) TotalRows  FROM[dbo].[TailorOrder] tailorOrder 
                                INNER JOIN[dbo].[Customer] cc on  tailorOrder.CustomerId = cc.CustomerId WHERE tailorOrder.TailorIdentityUserId = @TailorIdentityUserId AND tailorOrder.OrderStatus = @OrderStatus  {0}) [Count]
                                WHERE o.TailorIdentityUserId = @TailorIdentityUserId AND o.OrderStatus = @OrderStatus   {1} 
                                ORDER BY o.CreatedDateTime DESC
                                OFFSET (@PageNum-1)*@PageSize ROWS
                                FETCH NEXT @PageSize ROWS ONLY  ";



            var param = new DynamicParameters();
            if (!string.IsNullOrEmpty(searchConditions))
            {
                whereSql1 += " AND cc.FirstName LIKE @FirstName OR cc.LastName LIKE @LastName OR cc.PhoneNumber LIKE @PhoneNumber ";
                whereSql2 += " AND c.FirstName LIKE @FirstName OR c.LastName LIKE @LastName OR c.PhoneNumber LIKE @PhoneNumber ";


                param.Add("@FirstName", '%' + searchConditions + '%');
                param.Add("@LastName", '%' + searchConditions + '%');
                param.Add("@PhoneNumber", '%' + searchConditions + '%');
                param.Add("@OrderId", '%' + searchConditions + '%');
            }
            param.Add("@OrderStatus", orderStatusId);
            param.Add("@TailorIdentityUserId", tailorIdentityUserId);
            param.Add("@PageNum", pageNumber);
            param.Add("@PageSize", rowsPerPage);

            sql = string.Format(sql, whereSql1, whereSql2);
            var orderEntityDictionary = new Dictionary<int, entity.TailorOrderEntity>();

            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                //Multi map. also map customer info...
                var result = await connection.QueryAsync<entity.TailorOrderEntity, entity.CustomerEntity
                        , entity.TailorOrderStatusTypeEntity, entity.ProductEntity, entity.TailorOrderEntity>(sql, (o, c, ot, p) =>
                        {
                            entity.TailorOrderEntity orderEntityEntry = null;
                            if (!orderEntityDictionary.TryGetValue(o.OrderId, out orderEntityEntry))
                            {
                                orderEntityEntry = o;
                                orderEntityEntry.CustomerInfo = c;
                                orderEntityEntry.OrderStatusInfo = ot;
                                orderEntityEntry.ProductInfo = p;
                                orderEntityEntry.ProductMeasurement = new List<entity.TailorOrderMeasurementEntity>();
                                orderEntityDictionary.Add(orderEntityEntry.OrderId, orderEntityEntry);
                            }
                            //One to many mapping is done with the help  of sql json 
                            if (!string.IsNullOrEmpty(orderEntityEntry?.TailorOrderMeasurementJSON))
                            {
                                orderEntityEntry.ProductMeasurement = JsonConvert.DeserializeObject<List<entity.TailorOrderMeasurementEntity>>(orderEntityEntry.TailorOrderMeasurementJSON);
                            }
                            //tom.MeasurementTypeName = mt.MeasurementTypeName;
                            //orderEntityEntry.TailorOrderMeasurement.Add(tom);
                            return orderEntityEntry;
                        }, param, splitOn: "spliton1,spliton2,spliton3");
                return result.Distinct().ToList();


            }
        }

        //https://medium.com/dapper-net/one-to-many-mapping-with-dapper-55ae6a65cfd4
        //https://www.davepaquette.com/archive/2018/04/10/loading-related-entities-many-to-one-part-2.aspx




        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.TailorOrderEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.TailorOrderEntity>();
            }
        }

        public async Task<IEnumerable<entity.TailorOrderEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.TailorOrderEntity>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<entity.TailorOrderEntity>> GetDetailPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId, string searchConditions = null)
        {
            string whereSql1 = "   ";
            string whereSql2 = "   ";
            var sql = @"SELECT
                                 o.*,  TotalRows , 
								 (SELECT tom.*, mt.MeasurementTypeName FROM    TailorOrderMeasurement tom
                                INNER JOIN[dbo].[MeasurementType] mt on tom.MeasurementTypeId = mt.MeasurementTypeId
                                where  tom.OrderId = o.OrderId FOR JSON PATH) AS TailorOrderMeasurementJSON,
                                o.OrderId as spliton1,  
                                c.*, c.CustomerId as spliton2,                                                                   
                                ot.*, ot.OrderStatusTypeId as spliton3, 
                                p.*, p.ProductId as spliton4
                                FROM[dbo].[TailorOrder]  o
                                INNER JOIN[dbo].[Customer] c on o.CustomerId = c.CustomerId
                                INNER JOIN[dbo].[TailorOrderStatusType] ot on o.OrderStatus = ot.OrderStatusTypeId
                                LEFT JOIN[dbo].[Product] p on o.ProductId = p.ProductId
                                CROSS APPLY(SELECT COUNT(*) TotalRows  FROM[dbo].[TailorOrder] tailorOrder 
                                INNER JOIN[dbo].[Customer] cc on  tailorOrder.CustomerId = cc.CustomerId WHERE tailorOrder.TailorIdentityUserId = @TailorIdentityUserId {0}) [Count]
                                WHERE o.TailorIdentityUserId = @TailorIdentityUserId  {1}
                                ORDER BY o.CreatedDateTime DESC
                                OFFSET (@PageNum-1)*@PageSize ROWS
                                FETCH NEXT @PageSize ROWS ONLY  ";


            try
            {
                var param = new DynamicParameters();
                if (!string.IsNullOrEmpty(searchConditions))
                {
                    whereSql1 += " AND cc.FirstName LIKE @FirstName OR cc.LastName LIKE @LastName OR cc.PhoneNumber LIKE @PhoneNumber ";
                    whereSql2 += " AND c.FirstName LIKE @FirstName OR c.LastName LIKE @LastName OR c.PhoneNumber LIKE @PhoneNumber ";

                    param.Add("@FirstName", '%' + searchConditions + '%');
                    param.Add("@LastName", '%' + searchConditions + '%');
                    param.Add("@PhoneNumber", '%' + searchConditions + '%');
                    param.Add("@OrderId", '%' + searchConditions + '%');
                }
                param.Add("@PageNum", pageNumber);
                param.Add("@PageSize", rowsPerPage);
                param.Add("@TailorIdentityUserId", tailorIdentityUserId);
                sql = string.Format(sql, whereSql1, whereSql2);
                var orderEntityDictionary = new Dictionary<int, entity.TailorOrderEntity>();
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    //Multi map. also map customer info...
                    var result = await connection.QueryAsync<entity.TailorOrderEntity, entity.CustomerEntity
                        , entity.TailorOrderStatusTypeEntity, entity.ProductEntity, entity.TailorOrderEntity>(sql, (o, c, ot, p) =>
                       {
                           entity.TailorOrderEntity orderEntityEntry = null;
                           if (!orderEntityDictionary.TryGetValue(o.OrderId, out orderEntityEntry))
                           {
                               orderEntityEntry = o;
                               orderEntityEntry.CustomerInfo = c;
                               orderEntityEntry.OrderStatusInfo = ot;
                               orderEntityEntry.ProductInfo = p;
                               orderEntityEntry.ProductMeasurement = new List<entity.TailorOrderMeasurementEntity>();
                               orderEntityDictionary.Add(orderEntityEntry.OrderId, orderEntityEntry);
                           }
                           //One to many mapping is done with the help  of sql json 
                           if (!string.IsNullOrEmpty(orderEntityEntry?.TailorOrderMeasurementJSON))
                           {
                               orderEntityEntry.ProductMeasurement = JsonConvert.DeserializeObject<List<entity.TailorOrderMeasurementEntity>>(orderEntityEntry.TailorOrderMeasurementJSON);
                           }
                           //tom.MeasurementTypeName = mt.MeasurementTypeName;
                           //orderEntityEntry.TailorOrderMeasurement.Add(tom);
                           return orderEntityEntry;
                       }, param, splitOn: "spliton1,spliton2,spliton3");
                    return result.Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //https://raresql.com/2015/03/30/sql-server-how-to-get-total-row-count-from-offset-fetch-next-paging/


        public async Task<IEnumerable<entity.TailorOrderEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId, string searchConditions = null)
        {
            try
            {
                var sql = @"WITH Data_CTE AS (  SELECT o.*, c.* 
                            FROM TailorOrder o
                            INNER JOIN Customer c on o.CustomerId = c.CustomerId 
                            INNER JOIN CustomerTailor t ON c.CustomerId = t.CustomerId
                            WHERE t.TailorIdentityUserId = @TailorIdentityUserId ";

                //var sql = @"WITH Data_CTE AS ( SELECT c.*, t.tailorIdentityUserId FROM Customer c  INNER JOIN CustomerTailor t ON c.CustomerId = t.CustomerId WHERE t.TailorIdentityUserId = @TailorIdentityUserId ";
                var param = new DynamicParameters();
                if (!string.IsNullOrEmpty(searchConditions))
                {
                    sql += " AND c.FirstName LIKE @FirstName OR c.LastName LIKE @LastName OR c.PhoneNumber LIKE @PhoneNumber";
                    param.Add("@FirstName", '%' + searchConditions + '%');
                    param.Add("@LastName", '%' + searchConditions + '%');
                    param.Add("@PhoneNumber", '%' + searchConditions + '%');
                }
                sql += "), Count_CTE AS  (    SELECT COUNT(*) AS TotalRows FROM Data_CTE )  SELECT * FROM Data_CTE CROSS JOIN Count_CTE ORDER BY FirstName "
                       + " OFFSET(@PageNum - 1) * @PageSize ROWS"
                       + " FETCH NEXT @PageSize ROWS ONLY; ";
                param.Add("@PageNum", pageNumber);
                param.Add("@PageSize", rowsPerPage);
                param.Add("@TailorIdentityUserId", tailorIdentityUserId);
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    //Multi map. also map customer info...
                    return await connection.QueryAsync<entity.TailorOrderEntity>(sql, param);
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
        public async Task<int?> InsertAsync(entity.TailorOrderEntity entityToInsert)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        await connection.InsertAsync(entityToInsert, st => st.AttachToTransaction(transaction));
                        foreach (var orderItemToInsert in entityToInsert.ProductMeasurement)
                        {
                            orderItemToInsert.OrderId = entityToInsert.OrderId;
                            await connection.InsertAsync(orderItemToInsert, st => st.AttachToTransaction(transaction));
                            //foreach (var orderItemMeasurementToInsert in orderItemToInsert.)
                            //{
                            //    orderItemMeasurementToInsert.OrderId = entityToInsert.OrderId;
                            //    orderItemMeasurementToInsert.OrderItemId = orderItemToInsert.OrderItemId;
                            //    await connection.InsertAsync(orderItemMeasurementToInsert, st => st.AttachToTransaction(transaction));
                            //}
                        }

                        transaction.Commit();
                    }
                    return entityToInsert.OrderId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion     
        #region update 
        public async Task<bool> UpdateAsync(entity.TailorOrderEntity entityToUpdate)
        {
            try
            {
                bool tailorOrderUpdateResult = false;
                var sql = @" merge into TailorOrderMeasurement as Target
                             using (select @OrderId as OrderId ,@MeasurementTypeId as MeasurementTypeId  ) as Source
                             on(Target.OrderId = Source.OrderId AND Target.MeasurementTypeId = Source.MeasurementTypeId)
                             when matched then
                             update SET  Target.MeasurementTypeValue = @MeasurementTypeValue                                
                             when not matched by Target then
                             INSERT(MeasurementTypeId,  MeasurementTypeValue, OrderId) Values(@MeasurementTypeId, @MeasurementTypeValue, @OrderId) ;   ";
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        tailorOrderUpdateResult = await connection.UpdateAsync(entityToUpdate, st => st.AttachToTransaction(transaction));
                        foreach (var orderItemToUpdate in entityToUpdate.ProductMeasurement)
                        {
                            orderItemToUpdate.OrderId = entityToUpdate.OrderId;
                            await connection.ExecuteAsync(sql, new
                            {
                                OrderMeasurementId = orderItemToUpdate.OrderMeasurementId,
                                MeasurementTypeId = orderItemToUpdate.MeasurementTypeId,
                                MeasurementTypeValue = orderItemToUpdate.MeasurementTypeValue,
                                OrderId = orderItemToUpdate.OrderId,
                            }, transaction: transaction);
                        }
                        transaction.Commit();
                    }
                }
                return tailorOrderUpdateResult;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> UpdatePartialAsync(entity.TailorOrderEntity entityToUpdate)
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
                var sql = @" DELETE FROM TailorOrderItemMeasurement WHERE  OrderId = @OrderId;
                             DELETE FROM TailorOrderItem WHERE  OrderId = @OrderId;
                             DELETE FROM TailorOrderMeasurement WHERE OrderId = @OrderId;
                             DELETE FROM TailorOrder WHERE  OrderId = @OrderId ; ";
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        var result = await connection.ExecuteAsync(sql, new { OrderId = id }, transaction: transaction);
                        transaction.Commit();
                        if (result > 0)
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
        public async Task<bool> DeleteByCustomerIdAsync(int customerId)
        {
            try
            {
                var sql = @" DELETE FROM TailorOrderItemMeasurement WHERE  OrderId = @OrderId;
                             DELETE FROM TailorOrderItem WHERE  OrderId = @OrderId;
                             DELETE FROM TailorOrderMeasurement WHERE OrderId = @OrderId;
                             DELETE FROM TailorOrder WHERE  OrderId = @OrderId ; ";
                int result = 0;
                var ordersToDelete = await GetWhereAsync("SELECT * FROM TailorOrder Where CustomerId = @CustomerId", new { CustomerId = customerId });
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        foreach (var orderToDelete in ordersToDelete)
                        {
                            result += await connection.ExecuteAsync(sql, new { OrderId = orderToDelete.OrderId }, transaction: transaction);
                        }
                        transaction.Commit();
                        if (result > 0)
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

/* 
1:N mapping with Dapper and JSON
A nice way to deal with a very common request and complex objects 
*/

//https://medium.com/dapper-net/one-to-many-mapping-with-dapper-55ae6a65cfd4





//sql += "), Count_CTE AS  (    SELECT COUNT(*) AS TotalRows FROM Data_CTE )  SELECT * FROM Data_CTE CROSS JOIN Count_CTE ORDER BY FirstName "
//       + " OFFSET(@PageNum - 1) * @PageSize ROWS"
//       + " FETCH NEXT @PageSize ROWS ONLY; ";
//param.Add("@PageNum", pageNumber);
//param.Add("@PageSize", rowsPerPage);


// DELETE FROM  TailorOrderItem WHERE  OrderItemId = @OrderItemId;
//DELETE FROM TailorOrderItemMeasurement WHERE  OrderItemIdMeasurement =  @OrderItemIdMeasurement

/* 
 When not matched by source  AND Target.OrderItemId = @OrderItemId then
                          delete 

    When not matched by source AND Target.OrderItemId = @OrderItemId then 
                              delete 
 */
//https://stackoverflow.com/questions/5197173/merge-query-and-deleting-records

//         const string orderItemSql  = @" merge into TailorOrderItem as Target
//                                   using (select @OrderItemId as OrderItemId, @OrderId as OrderId ) as Source
//                                   on(Target.OrderItemId = Source.OrderItemId AND Target.OrderId = Source.OrderId )
//                                   when matched then
//                                   Update set Target.ProductId =@ProductId,
//                                   Target.WorkerIdentityUserId=@WorkerIdentityUserId,
//                                   Target.CustomerFamilyMemberId =@CustomerFamilyMemberId,
//                                   Target.Price =@Price,
//                                   Target.Remarks =@Remarks
//                                   when not matched by Target then
//                                   Insert (OrderId, ProductId, WorkerIdentityUserId, CustomerFamilyMemberId, Price, Remarks) 
//                                   VALUES (@OrderId, @ProductId, @WorkerIdentityUserId, @CustomerFamilyMemberId, @Price, @Remarks)
//                                   OUTPUT INSERTED.*; ";

//const string measurementSql = @" merge into TailorOrderItemMeasurement as Target
//                                 using (select @OrderItemIdMeasurement as OrderItemIdMeasurement ,@OrderItemId as OrderItemId  ) as Source
//                                 on(Target.OrderItemIdMeasurement = Source.OrderItemIdMeasurement AND Target.OrderItemId = Source.OrderItemId)
//                                 when matched then
//                                 update SET Target.MeasurementTypeId = @MeasurementTypeId,  Target.OrderItemId = @OrderItemId , Target.MeasurementTypeValue = @MeasurementTypeValue, Target.OrderId = @OrderId                                 
//                                 when not matched by Target then
//                                 INSERT(MeasurementTypeId, OrderItemId, MeasurementTypeValue, OrderId) Values(@MeasurementTypeId,@OrderItemId, @MeasurementTypeValue, @OrderId)
//                                 ; ";

//         try
//         {
//             using (var connection = _dbConnectionFactory.CreateConnection())
//             {
//                 bool tailorOrderUpdateResult= false;
//                 int ItemRowUpdateResultawait = 0;
//                 connection.Open();
//                 using (var transaction = connection.BeginTransaction())
//                 {
//                     tailorOrderUpdateResult = await connection.UpdateAsync(entityToUpdate, st => st.AttachToTransaction(transaction));
//                     foreach (var orderItemToUpdate in entityToUpdate.TailorOrderItems)
//                     {
//                         orderItemToUpdate.OrderId = entityToUpdate.OrderId;

//                           ItemRowUpdateResultawait  = connection.QuerySingle<int>(orderItemSql, new
//                          {
//                              OrderItemId = orderItemToUpdate.OrderItemId,
//                              OrderId = orderItemToUpdate.OrderId,
//                              ProductId = orderItemToUpdate.productId , 
//                              WorkerIdentityUserId = orderItemToUpdate.WorkerIdentityUserId > 0 ? orderItemToUpdate.WorkerIdentityUserId :null , 
//                              CustomerFamilyMemberId = orderItemToUpdate.CustomerFamilyMemberId > 0? orderItemToUpdate.CustomerFamilyMemberId:null , 
//                              Price = orderItemToUpdate.Price , 
//                              Remarks = orderItemToUpdate.Remarks
//                          }, transaction: transaction);

//                         foreach (var orderItemMeasurementToInsert in orderItemToUpdate.TailorOrderItemMeasurements)
//                         {
//                             orderItemMeasurementToInsert.OrderId = entityToUpdate.OrderId;
//                             orderItemMeasurementToInsert.OrderItemId = ItemRowUpdateResultawait > 0 ? ItemRowUpdateResultawait :  orderItemToUpdate.OrderItemId;
//                             await connection.ExecuteAsync(measurementSql, new
//                             {
//                                 OrderItemId= orderItemMeasurementToInsert.OrderItemId,
//                                 OrderItemIdMeasurement = orderItemMeasurementToInsert.OrderItemIdMeasurement,
//                                 MeasurementTypeId = orderItemMeasurementToInsert.MeasurementTypeId,
//                                 MeasurementTypeValue = orderItemMeasurementToInsert.MeasurementTypeValue,
//                                 OrderId = orderItemMeasurementToInsert.OrderId,
//                             }, transaction: transaction);                               
//                         }
//                     }
//                     transaction.Commit();
//                 }
//                 return tailorOrderUpdateResult;
//             }
//         }
//         catch (Exception ex)
//         {
//             throw ex;
//         }
//}
//const string @sql1 = @" merge into TailorOrderItemMeasurement as Target
//                        using (select @OrderItemIdMeasurement as OrderItemIdMeasurement) as Source
//                        on(Target.OrderItemIdMeasurement = Source.OrderItemIdMeasurement)
//                        when matched then
//                        update SET(MeasurementTypeId, MeasurementTypeValue, OrderId)
//                        Values(@MeasurementTypeId, @MeasurementTypeValue, @OrderId)
//                        when not matched by Target then
//                        INSERT(@MeasurementTypeId, MeasurementTypeValue, OrderId) Values(@MeasurementTypeId, @MeasurementTypeValue, @OrderId)
//                        When not matched by source then
//                        delete   ";


//    using (var connection = _dbConnectionFactory.CreateConnection())
//    {
//        connection.Open();
//        using (var transaction = connection.BeginTransaction())
//        {
//            //update order 
//        }
//        return await connection.UpdateAsync(entityToUpdate);
//    }
//}
//catch (Exception ex)
//{
//    throw ex;
//}

//try
//{
//    using (var connection = _dbConnectionFactory.CreateConnection())
//    {
//        connection.Open();
//        return await connection.UpdateAsync(entityToUpdate);
//    }
//}
//catch (Exception ex)
//{
//    throw ex;
//}
//}

//public async Task<bool> UpdatePartialAsync(entity.TailorOrderEntity entityToUpdate)
//{
//    try
//    {
//        using (var connection = _dbConnectionFactory.CreateConnection())
//        {
//            connection.Open();
//            return await connection.UpdateAsync(entityToUpdate);
//        }
//    }
//    catch (Exception ex)
//    {
//        throw ex;
//    }
//}


//#endregion

//#region Delete 
//public async Task<bool> DeleteByIdAsync(int id)
//{
//    try
//    {
//        var sql = @" DELETE FROM TailorOrderItemMeasurement WHERE  OrderId = @OrderId
//                             DELETE FROM TailorOrderItem WHERE  OrderId = @OrderId
//                             DELETE FROM TailorOrder WHERE  OrderId = @OrderId ";
//        using (var connection = _dbConnectionFactory.CreateConnection())
//        {
//            connection.Open();
//            using (var transaction = connection.BeginTransaction())
//            {
//                var result = await connection.ExecuteAsync(sql, new { OrderId = id }, transaction: transaction);
//                if (result > 0)
//                {
//                    return true;
//                }
//                return false;
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        throw ex;
//    }
//}
//        #endregion
//    }
//}


//using (var connection = _dbConnectionFactory.CreateConnection())
//{
//    connection.Open();
//    return await connection.GetAsync<entity.TailorOrderEntity>(new entity.TailorOrderEntity { OrderId = id });
//}


/*
        var sql = @"SELECT  
                             o.*,   o.OrderId as spliton1,  
                             c.*, c.CustomerId as spliton2,                                 
                             mt.*, mt.MeasurementTypeId as spliton3 , 
                             tom.*, tom.OrderMeasurementId as spliton4,
                             ot.*, ot.OrderStatusTypeId as spliton5, 
                             p.*, p.ProductId as spliton6

                            FROM [dbo].[TailorOrder] o  
                            INNER JOIN [dbo].[Customer] c on o.CustomerId = c.CustomerId	
                            INNER JOIN TailorOrderMeasurement tom on tom.OrderId = o.OrderId						
                            INNER JOIN [dbo].[MeasurementType] mt on tom.MeasurementTypeId = mt.MeasurementTypeId
                            INNER JOIN [dbo].[TailorOrderStatusType] ot on o.OrderStatus = ot.OrderStatusTypeId
                            INNER JOIN [dbo].[Product] p on o.ProductId = p.ProductId 								                              							

                            WHERE o.OrderId = @OrderId
                            ORDER BY o.CreatedDateTime DESC";

        */

/*

        @"SELECT  
                         o.*,  TotalRows , o.OrderId as spliton1,  
                         c.*, c.CustomerId as spliton2,  

                         mt.*, mt.MeasurementTypeId as spliton3 , 
                         tom.*, tom.OrderMeasurementId as spliton4,
                         ot.*, ot.OrderStatusTypeId as spliton5, 
                         p.*, p.ProductId as spliton6


                        FROM [dbo].[TailorOrder] o  
                        INNER JOIN [dbo].[Customer] c on o.CustomerId = c.CustomerId	
                        INNER JOIN TailorOrderMeasurement tom on tom.OrderId = o.OrderId						
                        INNER JOIN [dbo].[MeasurementType] mt on tom.MeasurementTypeId = mt.MeasurementTypeId
                        INNER JOIN [dbo].[TailorOrderStatusType] ot on o.OrderStatus = ot.OrderStatusTypeId
                        INNER JOIN [dbo].[Product] p on o.ProductId = p.ProductId 

                        CROSS APPLY (SELECT COUNT(*) TotalRows

                        FROM [dbo].[TailorOrder] WHERE o.TailorIdentityUserId = @TailorIdentityUserId  {0} ) [Count]

                            WHERE o.TailorIdentityUserId = @TailorIdentityUserId {1}
                            ORDER BY o.CreatedDateTime DESC									
                            OFFSET (@PageNum-1)*@PageSize ROWS
                            FETCH NEXT @PageSize ROWS ONLY ";
                            */
