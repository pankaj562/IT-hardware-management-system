using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class Storage
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    public class CreateStorage
    {
        public string Name { get; set; } = string.Empty;
    }
}