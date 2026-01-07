using System;

namespace ParkingSystem.DTOs
{
    public class BookingDTO
    {
        
        public Guid ParkingSlotId { get; set; }
        public string ParkingSlotName { get; set; } // لو تحب تظهر اسم الموقف
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
