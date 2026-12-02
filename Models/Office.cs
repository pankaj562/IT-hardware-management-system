using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class Office
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ProvinceId { get; set; } 
        public string? CityId { get; set; }
        public string Address { get; set; } = string.Empty;

    }
}