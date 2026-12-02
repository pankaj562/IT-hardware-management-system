using IT_Hardware_Inventory_Management_System.DataAccess;
using IT_Hardware_Inventory_Management_System.Models;
using System.Collections.Generic;

namespace IT_Hardware_Inventory_Management_System.Services
{
    public class AssetReportService
    {
        private readonly AssetReportRepository _repo;
        public AssetReportService(AssetReportRepository repo)
        {
            _repo = repo;
        }

        public AssetHistoryReport GetAssetHistory(int assetId)
        {
            var asset = _repo.GetAssetHistory(assetId);

            if (asset.Summary == null)
            {
                throw new KeyNotFoundException($"Asset History for Asset ID {assetId} was not found.");
            }

            return asset;
        }

        public List<ExpiringAssetDto> GetExpiringSoon(int daysAhead = 90)
        {
            var asset = _repo.GetExpiringSoon(daysAhead);

            if (asset == null)
            {
                throw new KeyNotFoundException($"No any Asset Expiring soon was found.");
            }

            return asset;
        }
    }
}
