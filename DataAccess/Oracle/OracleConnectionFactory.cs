using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace IT_Hardware_Inventory_Management_System.DataAccess.Oracle
{
    public class OracleConnectionFactory
    {
        private readonly string _connectionString;

        public OracleConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("OracleConnection");
        }
        public IDbConnection CreateConnection()
        {
            var connection = new OracleConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}
