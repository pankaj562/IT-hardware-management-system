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
    public class AssetAllocationRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public AssetAllocationRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }
        public int Insert(AllocateAsset item)
        {
            using (var conn =_connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_ASSET_ID", OracleDbType.Int32, item.Asset_Id);
                p.Add("p_EMPLOYEE_ID", OracleDbType.Int32, item.Employee_Id);
                p.Add("p_REMARKS", OracleDbType.Varchar2, item.Remarks ?? string.Empty);
                p.AddOutputParameter("p_id", OracleDbType.Int32);

                conn.Execute("PKG_ASSET_ALLOCATION.SP_ALLOCATE", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("p_id");
            }
        }

        public List<AssetAllocation> GetAll()
        {
            using (var conn =_connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<AssetAllocation>("PKG_ASSET_ALLOCATION.SP_GET_ALL", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public AssetAllocation GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                return conn.Query<AssetAllocation>("PKG_ASSET_ALLOCATION.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

        public void UpdateRemarks(int id, string remarks)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.Add("p_REMARKS", OracleDbType.Varchar2, remarks ?? string.Empty);
                conn.Execute("PKG_ASSET_ALLOCATION.SP_UPDATE_REMARKS", p, commandType: CommandType.StoredProcedure);
            }
        }

        public List<CurrAssetAllocation> GetCurrentlyAllocated()
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<CurrAssetAllocation>("PKG_ASSET_ALLOCATION.SP_GET_CURRENTLY_ALLOCATED", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }
    }
}
