using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace MyTailor.Infrastructure
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }

    public class SqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection CreateConnection()
        {
            var conn = new SqlConnection(_connectionString);
            //if (conn.State != ConnectionState.Open)
            //{
            //    conn.Close();
            //    conn.Open();
            //    return conn;
            //}
            return conn;
        }

        public string GetConnectionString
        {
            get { return _connectionString; }
        }
    }
}
