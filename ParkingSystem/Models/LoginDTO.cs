using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class LoginDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
