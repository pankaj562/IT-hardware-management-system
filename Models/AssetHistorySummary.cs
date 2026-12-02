using System;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class AssetHistorySummary
    {
        public int Id { get; set; }

        public string Model { get; set; }

        public string Serial_Number { get; set; }

        public string Asset_Type { get; set; }

        public string Asset_Make { get; set; }

        public DateTime? Purchase_Date { get; set; }

        public decimal? Purchase_Cost { get; set; }

        public DateTime? Adding_Date { get; set; }

        public DateTime? Warranty_Expiry_Date { get; set; }

        public string Warranty_Status { get; set; }

        public DateTime? Expected_Expiry_Date { get; set; }

        public string Status { get; set; }

        public decimal? Current_Book_Value { get; set; }

        public string? Current_Owner { get; set; }
    }
}