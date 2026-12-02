using System;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class AssetAllocation
    {
        public int Id { get; set; }

        public int Asset_Id { get; set; }

        public int Employee_Id { get; set; }


        public string Remarks { get; set; }

        public DateTime? Allocation_Date { get; set; }
    }
    public class CurrAssetAllocation
    {
        public int Id { get; set; }

        public int Asset_Id { get; set; }

        public string Allocated_To_Employee { get; set; }


        public string Remarks { get; set; }

        public DateTime? Allocation_Date { get; set; }
    }
    public class AllocateAsset
    {

        public int Asset_Id { get; set; }

        public int Employee_Id { get; set; }


        public string Remarks { get; set; }

        public DateTime? Allocation_Date { get; set; }
    }
}