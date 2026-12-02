using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class NewAsset
    {
        public int Id { get; set; }
        public int AssetTypeId { get; set; }
        public int AssetMakeId { get; set; }
        public string Model { get; set; }
        public int? MotherboardId { get; set; }
        public int? MemoryId { get; set; }
        public int? StorageId { get; set; }
        public int? OsId { get; set; }
        public string? Accessories { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public DateTime? AddingDate { get; set; }
        public DateTime? WarrantyExpiryDate { get; set; }
        public DateTime? ExpectedExpiryDate { get; set; }
        public string Status { get; set; }
    }
    public class CreateAsset
    {
        public int AssetTypeId { get; set; }
        public int AssetMakeId { get; set; }
        public string Model { get; set; }
        public int? MotherboardId { get; set; }
        public int? MemoryId { get; set; }
        public int? StorageId { get; set; }
        public int? OsId { get; set; }
        public string Accessories { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseCost { get; set; }
    }


}