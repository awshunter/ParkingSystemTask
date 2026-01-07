using System;
using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.DAL.Models
{
    public class Payment
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid BookingId { get; set; }  // FK ل Booking

        public Booking Booking { get; set; } // Navigation ل Booking

        [Required]
        public Guid UserId { get; set; } // رقم المستخدم اللي دفع

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Method { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; }

        [MaxLength(100)]
        public string TransactionRef { get; set; }

        
        [Required]
        public Guid CreatedBy { get; set; }
        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }

    }
}
