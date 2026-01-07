using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.Models
{
    public class RegisterDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        [Required]
        // هنا يمكنك إرسال "User" أو "Security"
        public string Role { get; set; }
    }
}
