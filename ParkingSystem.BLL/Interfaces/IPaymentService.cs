using ParkingSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingSystem.BLL.Services
{
    public interface IPaymentService
    {
        Task AddPaymentAsync(Payment payment);

        // ✅ جديد: نرجّع كل الدفعات عشان Dashboard يعرف مين دفع
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
    }
}
