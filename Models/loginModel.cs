using System.ComponentModel.DataAnnotations;

namespace IT_Hardware_Inventory_Management_System.Models
{
    public class loginModel
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
