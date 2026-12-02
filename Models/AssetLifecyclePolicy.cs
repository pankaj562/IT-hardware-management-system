using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class AssetLifecyclePolicy
    {
        public int Id { get; set; }
        public int AssetTypeId { get; set; }
        public int ExpectedLifespanYears { get; set; }
        public int WarrantyPeriodYears { get; set; }
        public string DepreciationMethod { get; set; } = string.Empty;
        public decimal SalvageValue { get; set; }
        public string End_Of_Life_Action { get; set; } = string.Empty;
    }
}