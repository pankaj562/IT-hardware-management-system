using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class Location
    {
        public string Name { get; set; } = string.Empty;
        public int CityId { get; set; }
        public int ProvinceId { get; set; }
    }
}