using Dapper;
using IT_Hardware_Inventory_Management_System.DataAccess.Oracle;
using IT_Hardware_Inventory_Management_System.Models;
using IT_Hardware_Inventory_Management_System.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace IT_Hardware_Inventory_Management_System.DataAccess
{
    public class NewAssetRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public NewAssetRepository(OracleConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory;
        }
        public int Insert(CreateAsset item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_ASSET_TYPE_ID", OracleDbType.Int32, item.AssetTypeId);
                p.Add("p_ASSET_MAKE_ID", OracleDbType.Int32, item.AssetMakeId);
                p.Add("p_MODEL", OracleDbType.Varchar2, item.Model ?? string.Empty);
                p.Add("p_MOTHERBOARD_ID", OracleDbType.Int32, item.MotherboardId);
                p.Add("p_MEMORY_ID", OracleDbType.Int32, item.MemoryId);
                p.Add("p_STORAGE_ID", OracleDbType.Int32, item.StorageId);
                p.Add("p_OS_ID", OracleDbType.Int32, item.OsId);
                p.Add("p_ACCESSORIES", OracleDbType.Varchar2, item.Accessories ?? string.Empty);
                p.Add("p_SERIAL_NUMBER", OracleDbType.Varchar2, item.SerialNumber ?? string.Empty);
                p.Add("p_VENDOR_ID", OracleDbType.Int32, item.VendorId);
                p.Add("p_PURCHASE_DATE", OracleDbType.Date, item.PurchaseDate);
                p.Add("p_PURCHASE_COST", OracleDbType.Decimal, item.PurchaseCost);
                p.AddOutputParameter("p_id", OracleDbType.Int32);

                conn.Execute("PKG_NEW_ASSET.SP_INSERT", p, commandType: CommandType.StoredProcedure);
                return p.Get<int>("p_id");
            }
        }

        public PagedResult<NewAsset> GetAll(int pageNumber, int pageSize)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_page_number", OracleDbType.Int32, pageNumber);
                p.Add("p_page_size", OracleDbType.Int32, pageSize);
                p.AddOutputParameter("p_total_count",OracleDbType.Int32);
                p.AddRefCursor("p_cursor");
                var items= conn.Query<NewAsset>("PKG_NEW_ASSET.SP_GET_ALL_PAGED", p, commandType: CommandType.StoredProcedure).ToList();
                int total_count = p.Get<int>("p_total_count");
                return new PagedResult<NewAsset>
                {
                    Items = items,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = total_count,
                    Message = items == null || items.Count == 0 ? "No records found" : "Success"
                };
            }
        }

        public NewAsset GetById(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.AddRefCursor("p_cursor");
                return conn.Query<NewAsset>("PKG_NEW_ASSET.SP_GET_BY_ID", p, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }

        public void Update(int id, CreateAsset item)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.Add("p_id", OracleDbType.Int32, id);
                p.Add("p_ASSET_TYPE_ID", OracleDbType.Int32, item.AssetTypeId);
                p.Add("p_ASSET_MAKE_ID", OracleDbType.Int32, item.AssetMakeId);
                p.Add("p_MODEL", OracleDbType.Varchar2, item.Model ?? string.Empty);
                p.Add("p_MOTHERBOARD_ID", OracleDbType.Int32, item.MotherboardId);
                p.Add("p_MEMORY_ID", OracleDbType.Int32, item.MemoryId);
                p.Add("p_STORAGE_ID", OracleDbType.Int32, item.StorageId);
                p.Add("p_OS_ID", OracleDbType.Int32, item.OsId);
                p.Add("p_ACCESSORIES", OracleDbType.Varchar2, item.Accessories ?? string.Empty);
                p.Add("p_SERIAL_NUMBER", OracleDbType.Varchar2, item.SerialNumber ?? string.Empty);
                p.Add("p_VENDOR_ID", OracleDbType.Int32, item.VendorId);
                p.Add("p_PURCHASE_DATE", OracleDbType.Date, item.PurchaseDate);
                p.Add("p_PURCHASE_COST", OracleDbType.Decimal, item.PurchaseCost);
                conn.Execute("PKG_NEW_ASSET.SP_UPDATE", p, commandType: CommandType.StoredProcedure);
            }
        }

        
        public List<NewAsset> GetAvailableStock()
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new IT_Hardware_Inventory_Management_System.DataAccess.Oracle.OracleDynamicParameters();
                p.AddRefCursor("p_cursor");
                return conn.Query<NewAsset>("PKG_NEW_ASSET.SP_GET_AVAILABLE_STOCK", p, commandType: CommandType.StoredProcedure).ToList();
            }
        }
    }
}
