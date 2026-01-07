using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.Repositories;
using ParkingSystem.DAL.utility;

namespace ParkingSystem.BLL.Services
{
    public class BookingService : IBookingService
    {
        private readonly IRepository<Booking> _bookingRepo;
        private readonly IRepository<ParkingSlot> _slotRepo;
        private readonly INotificationService _notifier;

        public BookingService(
            IRepository<Booking> bookingRepo,
            IRepository<ParkingSlot> slotRepo,
            INotificationService notifier)
        {
            _bookingRepo = bookingRepo;
            _slotRepo = slotRepo;
            _notifier = notifier;
        }

        // =============================================
        // ADD BOOKING (Active or Reserved)
        // =============================================
        public async Task AddBookingAsync(Booking booking)
        {
            // IMPORTANT: datetime-local يجي local غالباً
            if (booking.StartTime < DateTime.UtcNow.AddSeconds(5)) // سماحية 5 ثواني
                throw new Exception("Cannot book in the past.");

            if (booking.EndTime <= booking.StartTime)
                throw new Exception("End time must be after start time.");

            var slot = await _slotRepo.GetByIdAsync(booking.ParkingSlotId);
            if (slot == null)
                throw new Exception("Parking Slot does not exist.");

            if (!slot.IsAvailable)
                throw new Exception("Slot is already reserved.");

            // لازم يكون IRepository فيه FindAsync بيرجع IEnumerable (حسب كودك)
            var existingBookings = await _bookingRepo.FindAsync(b =>
                b.ParkingSlotId == booking.ParkingSlotId &&
                b.Status != BookingStatus.Cancelled);

            var overlap = existingBookings.FirstOrDefault(b =>
                booking.StartTime < b.EndTime && booking.EndTime > b.StartTime);

            if (overlap != null)
                throw new Exception("This slot is already booked for the selected time.");

            booking.Id = Guid.NewGuid();
            booking.CreatedOn = DateTime.UtcNow;

            // ✅ السعر ثابت: 5 لكل ساعة (تقريب للأعلى)
            booking.TotalPrice = (decimal)Math.Ceiling((booking.EndTime - booking.StartTime).TotalHours) * 5;

            // ✅ إذا Controller بعت Status=Reserved معناها حجز بدون دفع
            // غير هيك خليه Active (سلوكك القديم)
            if (booking.Status != BookingStatus.Reserved)
                booking.Status = BookingStatus.Active;

            // تأكد CreatedBy لا تكون null لو DB لا يسمح
            booking.CreatedBy ??= "System";

            await _bookingRepo.AddAsync(booking);

            // Lock Slot
            slot.IsAvailable = false;
            await _slotRepo.UpdateAsync(slot);

            // ✅ الحفظ يكون مرة وحدة
            await _bookingRepo.SaveAsync();
        }

        // =============================================
        // (Optional) Mark Booking Paid (لو بدك تربطها بصفحة الدفع)
        // =============================================
        public async Task MarkBookingAsPaidAsync(Guid bookingId, string updatedBy = "System")
        {
            var booking = await _bookingRepo.GetByIdAsync(bookingId);
            if (booking == null)
                throw new Exception("Booking not found.");

            // لو كان Reserved وصار دفع → يصير Active
            if (booking.Status == BookingStatus.Reserved)
            {
                booking.Status = BookingStatus.Active;
                booking.UpdatedOn = DateTime.UtcNow;
                booking.UpdatedBy = updatedBy;

                await _bookingRepo.UpdateAsync(booking);
                await _bookingRepo.SaveAsync();
            }
        }

        // =============================================
        // GET ACTIVE BOOKING FOR USER+SLOT
        // =============================================
        public async Task<Booking?> GetActiveBookingForUserSlotAsync(Guid userId, int slotId)
        {
            var bookings = await _bookingRepo.FindAsync(b =>
                b.UserId == userId &&
                b.ParkingSlotId == slotId &&
                b.Status == BookingStatus.Active);

            return bookings.FirstOrDefault();
        }

        // =============================================
        // UPDATE BOOKING
        // =============================================
        public async Task UpdateBookingAsync(Booking booking)
        {
            var existing = await _bookingRepo.GetByIdAsync(booking.Id);
            if (existing == null)
                throw new Exception("Booking not found.");

            existing.StartTime = booking.StartTime;
            existing.EndTime = booking.EndTime;


            // ✅ مهم: حدّث Status كمان
            existing.Status = booking.Status;

            // السعر ثابت: 5 لكل ساعة (تقريب للأعلى)
            existing.TotalPrice = (decimal)Math.Ceiling((existing.EndTime - existing.StartTime).TotalHours) * 5;

            existing.UpdatedOn = DateTime.UtcNow;
            existing.UpdatedBy = booking.UpdatedBy ?? "System";

            await _bookingRepo.UpdateAsync(existing);
            await _bookingRepo.SaveAsync();
        }

        // =============================================
        // DELETE BOOKING
        // =============================================
        public async Task DeleteBookingAsync(Guid id)
        {
            var booking = await _bookingRepo.GetByIdAsync(id);
            if (booking != null)
            {
                await _bookingRepo.DeleteAsync(booking);
                await _bookingRepo.SaveAsync();
            }
        }

        // =============================================
        // GETTERS
        // =============================================
        public async Task<IEnumerable<Booking>> GetAllBookingsAsync() =>
            await _bookingRepo.GetAllAsync();

        public async Task<Booking> GetBookingByIdAsync(Guid id) =>
            await _bookingRepo.GetByIdAsync(id);

        // =============================================
        // AUTO EXPIRE + Notification
        // Active -> Expired
        // Reserved -> ExpiredUnpaid
        // =============================================
        public async Task AutoExpireBookingsAsync()
        {
            var now = DateTime.Now;
            var all = await _bookingRepo.GetAllAsync();

            foreach (var b in all.Where(x =>
                x.Status == BookingStatus.Active ||
                x.Status == BookingStatus.Reserved))
            {
                var end = DateTime.SpecifyKind(b.EndTime, DateTimeKind.Local);

                if (now >= end)
                {
                    // ✅ لو كان Reserved معناها ما دفع -> ExpiredUnpaid
                    if (b.Status == BookingStatus.Reserved)
                        b.Status = BookingStatus.Unpaid;
                    else
                        b.Status = BookingStatus.Completed; // أو Completed إذا بتحب

                    b.UpdatedOn = DateTime.UtcNow;
                    b.UpdatedBy ??= "System";

                    await _bookingRepo.UpdateAsync(b);

                    // ✅ افتح السلوّت لأنه خلص وقت الحجز
                    var slot = await _slotRepo.GetByIdAsync(b.ParkingSlotId);
                    if (slot != null)
                    {
                        slot.IsAvailable = true;
                        await _slotRepo.UpdateAsync(slot);
                    }

                    // (اختياري) إشعار
                    await _notifier.SendBookingExpired(b.UserId, b.ParkingSlotId);
                }
            }

            await _bookingRepo.SaveAsync();
        }


        // =============================================
        // NOTIFY NEAR EXPIRY
        // (Active + Reserved)
        // =============================================
        public async Task NotifyNearExpiryAsync(int minutesBefore)
        {
            var now = DateTime.Now;
            var all = await _bookingRepo.GetAllAsync();

            foreach (var b in all.Where(x =>
                         x.Status == BookingStatus.Active ||
                         x.Status == BookingStatus.Reserved))
            {
                var end = DateTime.SpecifyKind(b.EndTime, DateTimeKind.Local);

                var minsLeft = (int)Math.Ceiling((end - now).TotalMinutes);

                // اشعار فقط لما يكون بين 1..minutesBefore
                if (minsLeft > 0 && minsLeft <= minutesBefore)
                {
                    await _notifier.SendBookingExpiring(b.UserId, b.ParkingSlotId, minsLeft);
                }
            }
        }
    }
}
