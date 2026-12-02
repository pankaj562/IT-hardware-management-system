namespace IT_Hardware_Inventory_Management_System.Models
{
    public class AssetAllocationHistory
    {
        public int Id { get; set; }
        public int Asset_Id { get; set; }
        public int Employee_Id { get; set; }
        public string Employee_Name { get; set; }
        public string Remarks { get; set; }
        public DateTime? Allocation_Date { get; set; }
    }

    public class AssetRevocationHistory
    {
        public int Id { get; set; }
        public int Asset_Id { get; set; }
        public int Employee_Id { get; set; }
        public string Employee_Name { get; set; }
        public string Reason { get; set; }
        public string Remarks { get; set; }
        public DateTime? Revocation_Date { get; set; }
    }

    public class AssetExpirationHistory
    {
        public int Id { get; set; }
        public int Asset_Id { get; set; }
        public int Current_Owner_Employee_Id { get; set; }
        public string Owner_At_Expiration { get; set; }
        public string Expiration_Reason { get; set; }
        public string Asset_Condition { get; set; }
        public string End_Of_Life_Action { get; set; }
        public decimal? Current_Salvage_Value { get; set; }
        public string Disposal_Vendor_Location { get; set; }
        public string Remarks { get; set; }
        public DateTime? Expiration_Date { get; set; }
    }
}
