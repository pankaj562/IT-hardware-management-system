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
    public class VendorSupplierRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public VendorSupplierRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }
        public int Insert(VendorSupplier item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_name", OracleDbType.Varchar2, item.Name);
                p.Add("p_CONTACT_NO", OracleDbType.Varchar2, item.ContactNo ?? string.Empty);
                p.Add("p_Email", OracleDbType.Varchar2, item.Email ?? string.Empty);
                p.Add("p_ContactPerson", OracleDbType.Varchar2, item.ContactPerson ?? string.Empty);
                p.Add("p_Address", OracleDbType.Varchar2, item.Address ?? string.Empty);
                p.Add("p_NTN_Number", OracleDbType.Varchar2, item.NTNNumber ?? string.Empty);
                p.Add("p_Status", OracleDbType.Varchar2, item.Status ?? string.Empty);
                p.AddOutputParameter("p_id", OracleDbType.Int32);
                conn.Execute("PKG_VENDOR.SP_INSERT", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("p_id");
            }
        }

        public List<VendorSupplier> GetAll()
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<VendorSupplier>("PKG_VENDOR.SP_GET_ALL", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public VendorSupplier GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                return conn.Query<VendorSupplier>("PKG_VENDOR.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

        public void Update(VendorSupplier item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, item.Id);
                p.Add("p_name", OracleDbType.Varchar2, item.Name);
                p.Add("p_CONTACT_NO", OracleDbType.Varchar2, item.ContactNo ?? string.Empty);
                p.Add("p_Email", OracleDbType.Varchar2, item.Email ?? string.Empty);
                p.Add("p_ContactPerson", OracleDbType.Varchar2, item.ContactPerson ?? string.Empty);
                p.Add("p_Address", OracleDbType.Varchar2, item.Address ?? string.Empty);
                p.Add("p_NTN_Number", OracleDbType.Varchar2, item.NTNNumber ?? string.Empty);
                p.Add("p_Status", OracleDbType.Varchar2, item.Status ?? string.Empty);
                conn.Execute("PKG_VENDOR.SP_UPDATE", p, commandType: CommandType.StoredProcedure);
            }
        }

        public void Delete(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())

            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                conn.Execute("PKG_VENDOR.SP_DELETE", p, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
