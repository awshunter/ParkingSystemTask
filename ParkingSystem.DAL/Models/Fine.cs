using System.ComponentModel.DataAnnotations;
using System;

namespace ParkingSystem.DAL.Models
{
    public class Fine
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public int ParkingSlotId { get; set; }
        public ParkingSlot ParkingSlot { get; set; }

        
        [MaxLength(20)]
        public string? PlateNumber { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(200)]
        public string Reason { get; set; }

        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedOn { get; set; }
        public Guid ViolatorId { get; set; }
    }
}