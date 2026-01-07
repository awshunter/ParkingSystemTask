using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.Repositories;
using ParkingSystem.DAL.utility;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ParkingSystem.BLL.Services
{
    public class FineService : IFineService
    {
        private readonly IRepository<Fine> _fineRepo;
        private readonly IRepository<Booking> _bookingRepo;
        private readonly IRepository<Payment> _paymentRepo;
        private readonly IRepository<ParkingSlot> _slotRepo;
        private readonly INotificationService _notifier;   // ✅ SignalR

        public FineService(
            IRepository<Fine> fineRepo,
            IRepository<Booking> bookingRepo,
            IRepository<Payment> paymentRepo,
            IRepository<ParkingSlot> slotRepo,
            INotificationService notifier)
        {
            _fineRepo = fineRepo;
            _bookingRepo = bookingRepo;
            _paymentRepo = paymentRepo;
            _slotRepo = slotRepo;
            _notifier = notifier;
        }

        public async Task<IEnumerable<Fine>> GetAllFinesAsync()
            => await _fineRepo.GetAllAsync();

        // ✅ Create Fine (عام)
        public async Task AddFineAsync(int slotId, Guid violatorId, string reason, decimal amount, string? plateNumber = null)
        {
            if (amount <= 0) throw new Exception("Amount must be > 0.");
            if (string.IsNullOrWhiteSpace(reason)) throw new Exception("Reason is required.");

            var slot = await _slotRepo.GetByIdAsync(slotId);
            if (slot == null) throw new Exception("Slot not found.");

            var fine = new Fine
            {
                Id = Guid.NewGuid(),
                ParkingSlotId = slotId,
                ViolatorId = violatorId,
                PlateNumber = string.IsNullOrWhiteSpace(plateNumber) ? null : plateNumber.Trim().ToUpper(),
                Reason = reason.Trim(),
                Amount = amount,
                IssuedAt = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow
            };

            await _fineRepo.AddAsync(fine);
            await _fineRepo.SaveAsync();

            // ✅ Notify user (SignalR) لو معروف
            if (violatorId != Guid.Empty)
            {
                await _notifier.SendFineIssued(violatorId, slotId, amount, fine.Reason);
            }
            else
            {
                // لو مش معروف، اعمل Broadcast (اختياري)
                await _notifier.Broadcast("Fine", $"Fine issued on slot {slotId} - {amount} JD");
            }
        }

        // ✅ Overstay: الحجز انتهى ولسّا السيارة موجودة (الأمن يقرر يطلعها)
        public async Task IssueOverstayFineAsync(int slotId, decimal amount, string? plateNumber = null)
        {
            // ✅ datetime-local بالحجز = Local
            var now = DateTime.Now;

            // هات آخر حجز على السلوط (الأحدث)
            var bookings = await _bookingRepo.FindAsync(b => b.ParkingSlotId == slotId);
            var last = bookings
                .OrderByDescending(b => b.EndTime)
                .FirstOrDefault();

            if (last == null)
                throw new Exception("No booking found for this slot.");

            var endLocal = DateTime.SpecifyKind(last.EndTime, DateTimeKind.Local);

            if (now <= endLocal)
                throw new Exception("Booking is still valid (not ended yet).");

            await AddFineAsync(
                slotId,
                last.UserId,
                $"Overstay: booking ended at {endLocal:yyyy-MM-dd HH:mm}",
                amount,
                plateNumber
            );
        }

        // ✅ Unpaid: حجز موجود لكن ما اندفع
        public async Task IssueUnpaidFineAsync(Guid bookingId, decimal amount, string? plateNumber = null)
        {
            var booking = await _bookingRepo.GetByIdAsync(bookingId);
            if (booking == null) throw new Exception("Booking not found.");

            var payments = await _paymentRepo.FindAsync(p => p.BookingId == booking.Id);
            var isPaid = payments.Any(p => p.Status == "Paid");

            if (isPaid)
                throw new Exception("Booking is already paid.");

            await AddFineAsync(
                booking.ParkingSlotId,
                booking.UserId,
                $"Unpaid booking: {booking.Id}",
                amount,
                plateNumber
            );
        }
    }
}
