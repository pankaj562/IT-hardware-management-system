using IT_Hardware_Inventory_Management_System.Models;
using System.Collections.Generic;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class AssetHistoryReport
    {
        public AssetHistorySummary Summary { get; set; }

        public List<AssetAllocationHistory> Allocations { get; set; } = new();

        public List<AssetRevocationHistory> Revocations { get; set; } = new();

        public List<AssetExpirationHistory> Expirations { get; set; } = new();
    }
}