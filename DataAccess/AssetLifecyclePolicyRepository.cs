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
    public class AssetLifecyclePolicyRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public AssetLifecyclePolicyRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }
        public int Insert(AssetLifecyclePolicy item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_AssetTypeID", OracleDbType.Int32, item.AssetTypeId);
                p.Add("p_ExpectedLifespanYears", OracleDbType.Int32, item.ExpectedLifespanYears);
                p.Add("p_WarrantyPeriodYears", OracleDbType.Int32, item.WarrantyPeriodYears);
                p.Add("p_DepreciationMethod", OracleDbType.Varchar2, item.DepreciationMethod ?? string.Empty);
                p.Add("p_SalvageValue", OracleDbType.Decimal, item.SalvageValue);
                p.Add("p_End_of_Life_Action", OracleDbType.Varchar2, item.End_Of_Life_Action ?? string.Empty);
                p.AddOutputParameter("p_id", OracleDbType.Int32);

                conn.Execute("PKG_ASSET_LIFECYCLE.SP_INSERT", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("p_id");
            }
        }

        public List<AssetLifecyclePolicy> GetAll()
        {
            using (var conn = _connectionFactory.CreateConnection())

            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<AssetLifecyclePolicy>("PKG_ASSET_LIFECYCLE.SP_GET_ALL", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public AssetLifecyclePolicy GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                return conn.Query<AssetLifecyclePolicy>("PKG_ASSET_LIFECYCLE.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

        public void Update(AssetLifecyclePolicy item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, item.Id);
                p.Add("p_AssetTypeID", OracleDbType.Int32, item.AssetTypeId);
                p.Add("p_ExpectedLifespanYears", OracleDbType.Int32, item.ExpectedLifespanYears);
                p.Add("p_WarrantyPeriodYears", OracleDbType.Int32, item.WarrantyPeriodYears);
                p.Add("p_DepreciationMethod", OracleDbType.Varchar2, item.DepreciationMethod ?? string.Empty);
                p.Add("p_SalvageValue", OracleDbType.Decimal, item.SalvageValue);
                p.Add("p_End_of_Life_Action", OracleDbType.Varchar2, item.End_Of_Life_Action ?? string.Empty);
                conn.Execute("PKG_ASSET_LIFECYCLE.SP_UPDATE", p, commandType: CommandType.StoredProcedure);
            }
        }

        public void Delete(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                conn.Execute("PKG_ASSET_LIFECYCLE.SP_DELETE", p, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
