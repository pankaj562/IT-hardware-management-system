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
    public class AssetTypeRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public AssetTypeRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }
        public int Insert(AssetType item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_name", OracleDbType.Varchar2, item.Name);
                p.Add("p_prefix", OracleDbType.Varchar2, item.Prefix);
                p.AddOutputParameter("p_id", OracleDbType.Int32);

                conn.Execute("PKG_ASSET_TYPE.SP_INSERT", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("p_id");
            }
        }

        public List<AssetType> GetAll()
        {
            try
            {
                using (var conn=_connectionFactory.CreateConnection())
                {
                   

                    var p = new OracleDynamicParameters();
                    p.AddRefCursor("p_cursor");

                    var result = conn.Query<AssetType>(
                        "PKG_ASSET_TYPE.SP_GET_ALL",
                        p,
                        commandType: CommandType.StoredProcedure);

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public AssetType GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                var result = conn.Query<AssetType>("PKG_ASSET_TYPE.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public void Update(AssetType item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, item.Id);
                p.Add("p_name", OracleDbType.Varchar2, item.Name);
                p.Add("p_prefix", OracleDbType.Varchar2, item.Prefix);

                conn.Execute("PKG_ASSET_TYPE.SP_UPDATE", p, commandType: CommandType.StoredProcedure);
            }
        }

        public void Delete(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                conn.Execute("PKG_ASSET_TYPE.SP_DELETE", p, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
