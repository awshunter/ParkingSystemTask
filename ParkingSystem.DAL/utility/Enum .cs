using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ParkingSystem.DAL.utility
{

    public enum BookingStatus
    {
        Reserved,
        Pending,
        Active,
        Inactive,
        Completed,
        Expired,
        Unpaid,
        Cancelled,
        Paid,
        Fined

    }

    public enum UserRole
    {
      
        [Description("Security Officer")]
        Security = 1,

        [Description("Regular User")]
        User = 2
    }


  
}
