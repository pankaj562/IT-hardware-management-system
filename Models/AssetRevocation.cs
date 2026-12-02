using System;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class AssetRevocation
    {
        public int Id { get; set; }

        public int Asset_Id { get; set; }

        public int Employee_Id { get; set; }


        public string Reason { get; set; }

        public string Remarks { get; set; }

        public DateTime? Revocation_Date { get; set; }
    }
    public class RevokeAsset
    {
        public int Asset_Id { get; set; }



        public string Reason { get; set; }

        public string Remarks { get; set; }
    }
}