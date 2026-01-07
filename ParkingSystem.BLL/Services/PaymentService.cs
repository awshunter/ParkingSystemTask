using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingSystem.BLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepository<Payment> _paymentRepo;

        public PaymentService(IRepository<Payment> paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }

        public async Task AddPaymentAsync(Payment payment)
        {
            await _paymentRepo.AddAsync(payment);
            await _paymentRepo.SaveAsync();
        }

        public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
            => await _paymentRepo.GetAllAsync();
    }
}
