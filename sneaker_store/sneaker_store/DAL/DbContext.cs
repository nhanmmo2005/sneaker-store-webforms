using System;
using System.Configuration;
using System.Data.SqlClient;

namespace sneaker_store.DAL
{
    public class DbContext
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["SneakerStoreConnection"].ConnectionString;

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}