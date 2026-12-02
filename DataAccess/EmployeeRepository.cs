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
    public class EmployeeRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public EmployeeRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }
        

        public PagedResult<Employee> GetAll(int pageNumber, int pageSize)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_page_number", OracleDbType.Int32, pageNumber);
                p.Add("p_page_size", OracleDbType.Int32, pageSize);
                p.AddOutputParameter("p_total_count", OracleDbType.Int32);
                p.AddRefCursor("p_cursor");
                var items = conn.Query<Employee>("PKG_EMPLOYEE.SP_GET_ALL", p, commandType: CommandType.StoredProcedure).ToList();
                int total_count = p.Get<int>("p_total_count");
                return new PagedResult<Employee>
                {
                    Items = items,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = total_count,
                    Message = items == null || items.Count == 0 ? "No records found" : "Success"
                };
            }
        }

        public Employee GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                return conn.Query<Employee>("PKG_EMPLOYEE.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

        
    }
}
