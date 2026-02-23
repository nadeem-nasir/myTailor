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
    public class CustomerRepository: RepositoryBase, ICustomerRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;
        private readonly ITailorOrderRepository _tailorOrderRepository;
        public CustomerRepository(SqlConnectionFactory dbConnectionFactory, ITailorOrderRepository tailorOrderRepository)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _tailorOrderRepository = tailorOrderRepository;
        }

        #region Get and Find 

        /// <summary>
        /// get by Id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<entity.CustomerEntity> GetByIdAsync(int id)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();

                return await connection.GetAsync<entity.CustomerEntity>(new entity.CustomerEntity { CustomerId = id });
            }
        }
        /// <summary>
        /// get all 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<entity.CustomerEntity>> GetAllAsync()
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.FindAsync<entity.CustomerEntity>();
            }
        }

        public async Task<entity.CustomerEntity> GetCustomerWithMeasurementAsync(int customerId)
        {
            var sql = @" SELECT c.*, c.CustomerId as spliton1, cm.*, cm.CustomerMeasurementId as spliton2, mt.* FROM 
                        Customer c 
                        RIGHT JOIN CustomerMeasurement cm on c.CustomerId = cm.CustomerId                         
                        INNER JOIN MeasurementType mt on cm.MeasurementTypeId = mt.MeasurementTypeId                        
                        WHERE c.CustomerId = @CustomerId  ";
            var param = new DynamicParameters();
            param.Add("@CustomerId", customerId);
            var customerEntityDictionary = new Dictionary<int, entity.CustomerEntity>();
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                var result = await connection.QueryAsync<entity.CustomerEntity, entity.CustomerMeasurementEntity, entity.MeasurementTypeEntity, entity.CustomerEntity>(sql, (c, cm, mt)=>
                {
                    entity.CustomerEntity customerEntityEntry = null;
                    if (!customerEntityDictionary.TryGetValue(c.CustomerId, out customerEntityEntry))
                    {
                        customerEntityEntry = c;                      
                        customerEntityEntry.CustomerMeasurementEntity = new List<entity.CustomerMeasurementEntity>();
                        customerEntityDictionary.Add(customerEntityEntry.CustomerId, customerEntityEntry);                      
                    }
                  
                    if (!customerEntityEntry.CustomerMeasurementEntity.Any(cc=> cc.MeasurementTypeId == mt.MeasurementTypeId))
                    {
                        cm.MeasurementTypeName = mt.MeasurementTypeName;
                        customerEntityEntry.CustomerMeasurementEntity.Add(cm);
                    }
                    return customerEntityEntry;
                }, param, splitOn: "spliton1,spliton2");
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<entity.CustomerMeasurementEntity>> GetCustomerMeasurementAsync(int customerId)
        {
            using (var connection = _dbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return await connection.QueryAsync<entity.CustomerMeasurementEntity>("SELECT * FROM CustomerMeasurement WHERE CustomerId = @CustomerId", new { CustomerId = customerId });
            }
        }

            public async Task<IEnumerable<entity.CustomerEntity>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.CustomerEntity>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<entity.CustomerEntity>> GetPageListAsync(int pageNumber, int rowsPerPage, int tailorIdentityUserId, string searchConditions = null)
        {
            try
            {
                var sql = @"WITH Data_CTE AS ( SELECT c.*, t.tailorIdentityUserId FROM Customer c  INNER JOIN CustomerTailor t ON c.CustomerId = t.CustomerId WHERE t.TailorIdentityUserId = @TailorIdentityUserId ";
                var param = new DynamicParameters();               
                if (!string.IsNullOrEmpty(searchConditions))
                {
                    sql += " AND FirstName LIKE @FirstName OR LastName LIKE @LastName OR PhoneNumber LIKE @PhoneNumber";
                    param.Add("@FirstName", '%' + searchConditions + '%');
                    param.Add("@LastName", '%' + searchConditions + '%');
                    param.Add("@PhoneNumber", '%' + searchConditions + '%');
                }
                sql += "), Count_CTE AS  (    SELECT COUNT(*) AS TotalRows FROM Data_CTE )  SELECT * FROM Data_CTE CROSS JOIN Count_CTE ORDER BY CreatedDateTime DESC "
                       + " OFFSET(@PageNum - 1) * @PageSize ROWS"
                       + " FETCH NEXT @PageSize ROWS ONLY; ";
                param.Add("@PageNum", pageNumber);
                param.Add("@PageSize", rowsPerPage);
                param.Add("@TailorIdentityUserId", tailorIdentityUserId);
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    return await connection.QueryAsync<entity.CustomerEntity>(sql, param);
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
        public async Task<int?> InsertAsync(entity.CustomerEntity entityToInsert, int tailorIdentityUserId)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    await connection.InsertAsync(entityToInsert);
                    await connection.InsertAsync(new entity.CustomerTailorEntity
                    {
                        CustomerId = entityToInsert.CustomerId,
                        TailorIdentityUserId = tailorIdentityUserId
                    });
                    return entityToInsert.CustomerId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region update 
        public async Task<bool> UpdateAsync(entity.CustomerEntity entityToUpdate)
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

        public async Task<bool> UpdateCreatedDateTimeAsync(int customerId , DateTime createdDateTime)
        {
            try
            {
                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    var result = await connection.ExecuteAsync("Update Customer SET CreatedDateTime = @CreatedDateTime  WHERE CustomerId = @CustomerId", 
                        new { CreatedDateTime = createdDateTime, CustomerId  = customerId });
                    if (result > 0)
                    {
                        return true;
                    }
                    return false;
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
                //delete orders 
                var deleteOrder = await _tailorOrderRepository.DeleteByCustomerIdAsync(id);
                int result = 0;
                //Delete customer info 
                var sql = @" DELETE FROM CustomerTailor WHERE CustomerId = @CustomerId
                             DELETE FROM CustomerFamilyMember WHERE CustomerId = @CustomerId
                             DELETE FROM Customer WHERE CustomerId = @CustomerId ";

                using (var connection = _dbConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        result += await connection.ExecuteAsync(sql, new { CustomerId =id }, transaction: transaction);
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
