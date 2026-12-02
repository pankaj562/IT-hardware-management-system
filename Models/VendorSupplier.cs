using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class VendorSupplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string NTNNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class CreateVendor
    {
        public string Name { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string NTNNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}