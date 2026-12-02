using Dapper;
using IT_Hardware_Inventory_Management_System.DataAccess.Oracle;
using IT_Hardware_Inventory_Management_System.Models;
using IT_Hardware_Inventory_Management_System.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
namespace IT_Hardware_Inventory_Management_System.DataAccess
{
    public class AssetReportRepository
    {
        private readonly OracleConnectionFactory _connectionFactory;

        public AssetReportRepository(OracleConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public AssetHistoryReport GetAssetHistory(int assetId)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var report = new AssetHistoryReport();


                var p1 = new OracleDynamicParameters();
                p1.Add("p_asset_id", OracleDbType.Int32, assetId);
                p1.AddRefCursor("p_cursor");

                var oraConn = conn as OracleConnection;
                if (oraConn != null)
                {
                    using (var cmd = oraConn.CreateCommand())
                    {
                        cmd.CommandText = "PKG_ASSET_REPORT.SP_GET_ASSET_SUMMARY";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.BindByName = true;
                        p1.AddParameters(cmd, null);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var summary = new AssetHistorySummary();

                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    var name = reader.GetName(i).ToUpperInvariant();
                                    object rawVal = null;
                                    try
                                    {
                                        rawVal = reader.GetOracleValue(i);
                                    }
                                    catch
                                    {
                                        try { rawVal = reader.GetValue(i); } catch { rawVal = null; }
                                    }

                                    if (rawVal == null || rawVal is DBNull) continue;

                                    switch (name)
                                    {
                                        case "ID":
                                            var iid = TryConvertInt(rawVal);
                                            if (iid.HasValue) summary.Id = iid.Value;
                                            break;
                                        case "MODEL":
                                            summary.Model = rawVal.ToString();
                                            break;
                                        case "SERIAL_NUMBER":
                                            summary.Serial_Number = rawVal.ToString();
                                            break;
                                        case "ASSET_TYPE":
                                            summary.Asset_Type = rawVal.ToString();
                                            break;
                                        case "ASSET_MAKE":
                                            summary.Asset_Make = rawVal.ToString();
                                            break;
                                        case "PURCHASE_DATE":
                                            var pd = TryConvertDateTime(rawVal);
                                            if (pd.HasValue) summary.Purchase_Date = pd.Value;
                                            break;
                                        case "PURCHASE_COST":
                                            summary.Purchase_Cost = TryConvertDecimal(rawVal);
                                            break;
                                        case "ADDING_DATE":
                                            var ad = TryConvertDateTime(rawVal);
                                            if (ad.HasValue) summary.Adding_Date = ad.Value;
                                            break;
                                        case "WARRANTY_EXPIRY_DATE":
                                            var wd = TryConvertDateTime(rawVal);
                                            if (wd.HasValue) summary.Warranty_Expiry_Date = wd.Value;
                                            break;
                                        case "WARRANTY_STATUS":
                                            summary.Warranty_Status = rawVal.ToString();
                                            break;
                                        case "EXPECTED_EXPIRY_DATE":
                                            var ed = TryConvertDateTime(rawVal);
                                            if (ed.HasValue) summary.Expected_Expiry_Date = ed.Value;
                                            break;
                                        case "STATUS":
                                            summary.Status = rawVal.ToString();
                                            break;
                                        case "CURRENT_BOOK_VALUE":
                                            summary.Current_Book_Value = TryConvertDecimal(rawVal);
                                            break;
                                        case "CURRENT_OWNER":
                                            summary.Current_Owner = rawVal.ToString();
                                            break;
                                    }
                                }

                                report.Summary = summary;
                            }
                        }
                    }
                }
                else
                {
                    var rawSummary = conn.Query(
                        "PKG_ASSET_REPORT.SP_GET_ASSET_SUMMARY",
                        p1,
                        commandType: CommandType.StoredProcedure
                    ).FirstOrDefault();

                    if (rawSummary != null)
                    {
                        var dict = rawSummary as IDictionary<string, object>;
                        if (dict != null)
                        {
                            var summary = new AssetHistorySummary();
                            object val;
                            if (dict.TryGetValue("ID", out val) && val != null) { var i = TryConvertInt(val); if (i.HasValue) summary.Id = i.Value; }
                            if (dict.TryGetValue("MODEL", out val) && val != null) summary.Model = val.ToString();
                            if (dict.TryGetValue("SERIAL_NUMBER", out val) && val != null) summary.Serial_Number = val.ToString();
                            if (dict.TryGetValue("ASSET_TYPE", out val) && val != null) summary.Asset_Type = val.ToString();
                            if (dict.TryGetValue("ASSET_MAKE", out val) && val != null) summary.Asset_Make = val.ToString();
                            if (dict.TryGetValue("PURCHASE_DATE", out val) && val != null) { var dt = TryConvertDateTime(val); if (dt.HasValue) summary.Purchase_Date = dt.Value; }
                            if (dict.TryGetValue("PURCHASE_COST", out val) && val != null) summary.Purchase_Cost = TryConvertDecimal(val);
                            if (dict.TryGetValue("ADDING_DATE", out val) && val != null) { var dt = TryConvertDateTime(val); if (dt.HasValue) summary.Adding_Date = dt.Value; }
                            if (dict.TryGetValue("WARRANTY_EXPIRY_DATE", out val) && val != null) { var dt = TryConvertDateTime(val); if (dt.HasValue) summary.Warranty_Expiry_Date = dt.Value; }
                            if (dict.TryGetValue("WARRANTY_STATUS", out val) && val != null) summary.Warranty_Status = val.ToString();
                            if (dict.TryGetValue("EXPECTED_EXPIRY_DATE", out val) && val != null) { var dt = TryConvertDateTime(val); if (dt.HasValue) summary.Expected_Expiry_Date = dt.Value; }
                            if (dict.TryGetValue("STATUS", out val) && val != null) summary.Status = val.ToString();
                            if (dict.TryGetValue("CURRENT_BOOK_VALUE", out val) && val != null) summary.Current_Book_Value = TryConvertDecimal(val);
                            if (dict.TryGetValue("CURRENT_OWNER", out val) && val != null) summary.Current_Owner = val.ToString();
                            report.Summary = summary;
                        }
                    }
                }



                report.Allocations = QueryRefCursorList<AssetAllocationHistory>(conn, "PKG_ASSET_REPORT.SP_GET_ASSET_ALLOCATIONS", assetId);
                report.Revocations = QueryRefCursorList<AssetRevocationHistory>(conn, "PKG_ASSET_REPORT.SP_GET_ASSET_REVOCATIONS", assetId);
                report.Expirations = QueryRefCursorList<AssetExpirationHistory>(conn, "PKG_ASSET_REPORT.SP_GET_ASSET_EXPIRATIONS", assetId);
                report.Allocations = report.Allocations.Any() ? report.Allocations : null;
                report.Revocations = report.Revocations.Any() ? report.Revocations : null;
                report.Expirations = report.Expirations.Any() ? report.Expirations : null;

                return report;
            }
        }

        private static decimal? TryConvertDecimal(object val)
        {
            if (val == null) return null;
            var sVal = val.ToString();
            if (!string.IsNullOrWhiteSpace(sVal))
            {
                if (decimal.TryParse(sVal, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                    return parsed;
            }
            try
            {
                return Convert.ToDecimal(val);
            }
            catch
            {
                return null;
            }
        }

        private static int? TryConvertInt(object val)
        {
            if (val == null) return null;
            var s = val.ToString();
            if (!string.IsNullOrWhiteSpace(s) && int.TryParse(s, out var parsed)) return parsed;
            try
            {
                return Convert.ToInt32(val);
            }
            catch
            {
                return null;
            }
        }

        private static DateTime? TryConvertDateTime(object val)
        {
            if (val == null) return null;
            var s = val.ToString();
            if (!string.IsNullOrWhiteSpace(s) && DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)) return parsed;
            try
            {
                return Convert.ToDateTime(val);
            }
            catch
            {
                return null;
            }
        }

        private List<T> QueryRefCursorList<T>(IDbConnection conn, string proc, int assetId)
        {
            var p = new OracleDynamicParameters();
            p.Add("p_asset_id", OracleDbType.Int32, assetId);
            p.AddRefCursor("p_cursor");
            return conn.Query<T>(proc, p, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<ExpiringAssetDto> GetExpiringSoon(int daysAhead = 90)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                var p = new OracleDynamicParameters();

                p.Add("p_days_ahead", OracleDbType.Int32, daysAhead);
                p.AddRefCursor("p_cursor");

                return conn.Query<ExpiringAssetDto>(
                    "PKG_ASSET_REPORT.SP_GET_EXPIRING_SOON_REPORT",
                    p,
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }
    }
}