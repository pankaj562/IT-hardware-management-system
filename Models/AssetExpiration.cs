using System;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class AssetExpiration
    {
        public int Id { get; set; }

        public int Asset_Id { get; set; }

        public int? Current_Owner_Employee_Id { get; set; }

        public string Expiration_Reason { get; set; }

        public string Asset_Condition { get; set; }

        public string End_Of_Life_Action { get; set; }

        public decimal? Current_Salvage_Value { get; set; }

        public string Disposal_Vendor_Location { get; set; }

        public string Remarks { get; set; }

        public DateTime? Expiration_Date { get; set; }
    }
    public class ExpireAsset
    {

        public int Asset_Id { get; set; }

        public string Expiration_Reason { get; set; }

        public string Asset_Condition { get; set; }

        public string End_Of_Life_Action { get; set; }

        public decimal? Current_Salvage_Value { get; set; }

        public string Disposal_Vendor_Location { get; set; }

        public string Remarks { get; set; }
    }
}