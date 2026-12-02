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
    public class MotherboardRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public MotherboardRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }
        public int Insert(Motherboard item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_name", OracleDbType.Varchar2, item.Name);
                p.AddOutputParameter("p_id", OracleDbType.Int32);
                conn.Execute("PKG_MOTHERBOARD.SP_INSERT", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("p_id");
            }
        }

        public List<Motherboard> GetAll()
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<Motherboard>("PKG_MOTHERBOARD.SP_GET_ALL", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public Motherboard GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                return conn.Query<Motherboard>("PKG_MOTHERBOARD.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

        public void Update(Motherboard item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, item.Id);
                p.Add("p_name", OracleDbType.Varchar2, item.Name);
                conn.Execute("PKG_MOTHERBOARD.SP_UPDATE", p, commandType: CommandType.StoredProcedure);
            }
        }

        public void Delete(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                conn.Execute("PKG_MOTHERBOARD.SP_DELETE", p, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
