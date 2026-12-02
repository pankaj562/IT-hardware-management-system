using System;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class ExpiringAssetDto
    {
        public int Id { get; set; }

        public string Model { get; set; }

        public string Serial_Number { get; set; }

        public string Asset_Type { get; set; }

        public string Status { get; set; }

        public DateTime? Expected_Expiry_Date { get; set; }

        public int Days_Remaining { get; set; }
    }
}