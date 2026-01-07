using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ParkingSystem.DAL.Models
{
    public class ParkingSlot
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public bool IsAvailable { get; set; }

        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Fine> Fines { get; set; }
    }
}