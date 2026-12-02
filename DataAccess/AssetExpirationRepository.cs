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
    public class AssetExpirationRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public AssetExpirationRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }
        public int Insert(ExpireAsset item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_ASSET_ID", OracleDbType.Int32, item.Asset_Id);
                p.Add("p_EXPIRATION_REASON", OracleDbType.Varchar2, item.Expiration_Reason ?? string.Empty);
                p.Add("p_ASSET_CONDITION", OracleDbType.Varchar2, item.Asset_Condition ?? string.Empty);
                p.Add("p_END_OF_LIFE_ACTION", OracleDbType.Varchar2, item.End_Of_Life_Action ?? string.Empty);
                p.Add("p_CURRENT_SALVAGE_VALUE", OracleDbType.Decimal, item.Current_Salvage_Value);
                p.Add("p_DISPOSAL_VENDOR_LOCATION", OracleDbType.Varchar2, item.Disposal_Vendor_Location ?? string.Empty);
                p.Add("p_REMARKS", OracleDbType.Varchar2, item.Remarks ?? string.Empty);
                p.AddOutputParameter("p_id", OracleDbType.Int32);

                conn.Execute("PKG_ASSET_EXPIRATION.SP_EXPIRE", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("p_id");
            }
        }

        public List<AssetExpiration> GetAll()
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<AssetExpiration>("PKG_ASSET_EXPIRATION.SP_GET_ALL", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public AssetExpiration GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                return conn.Query<AssetExpiration>("PKG_ASSET_EXPIRATION.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

        public void UpdateRemarks(int id, string remarks)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.Add("p_REMARKS", OracleDbType.Varchar2, remarks ?? string.Empty);
                conn.Execute("PKG_ASSET_EXPIRATION.SP_UPDATE_REMARKS", p, commandType: CommandType.StoredProcedure);
            }
        }

        public List<NewAsset> GetExpiringSoon()
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<NewAsset>("PKG_ASSET_EXPIRATION.SP_GET_EXPIRING_SOON", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }
    }
}
