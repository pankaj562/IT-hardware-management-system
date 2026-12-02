using Dapper;
using IT_Hardware_Inventory_Management_System.DataAccess.Oracle;
using IT_Hardware_Inventory_Management_System.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace IT_Hardware_Inventory_Management_System.DataAccess
{
    public class DepartmentRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public DepartmentRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }

        public List<Department> GetAll()
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<Department>("PKG_DEPARTMENT.SP_GET_ALL", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public Department GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                return conn.Query<Department>("PKG_DEPARTMENT.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

    }
}