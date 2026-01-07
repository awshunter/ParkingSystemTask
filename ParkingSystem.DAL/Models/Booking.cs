using ParkingSystem.DAL.utility;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static ParkingSystem.DAL.utility.BookingStatus;

namespace ParkingSystem.DAL.Models
{
    public class Booking
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public Guid UserId { get; set; }  // لازم يكون موجود


        [Required]
        public int ParkingSlotId { get; set; }
        [Required]
        public ParkingSlot? ParkingSlot { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public BookingStatus Status { get; set; }

        public bool FineIssued { get; set; } = false;


        [Required]
        public decimal TotalPrice { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        


        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public Payment? Payment { get; set; }
    }
}
