using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingSystem.BLL.Services;
using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ParkingSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IParkingSlotService _slotService;
        private readonly IFineService _fineService;
        private readonly IPaymentService _paymentService;
        private readonly IUserService _userService; 

        public DashboardController(
            IBookingService bookingService,
            IParkingSlotService slotService,
            IFineService fineService,
            IPaymentService paymentService,
            IUserService userService) 
        {
            _bookingService = bookingService;
            _slotService = slotService;
            _fineService = fineService;
            _paymentService = paymentService;
            _userService = userService;
        }
        public async Task<IActionResult> Index()
        {
            var role = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value ?? "User";
            ViewBag.Role = role;

            var slots = await _slotService.GetAllSlotsAsync();
            ViewBag.Slots = slots.Select(s => new { s.Id, s.Name, s.IsAvailable }).ToList();

            // 1. إنشاء خريطة تربط Slot Id بالاسم لتسهيل البحث
            var slotNameMap = slots.ToDictionary(s => s.Id, s => s.Name);

            // 2. جلب جميع المستخدمين وإنشاء خريطة UserId -> UserName
            var allUsers = await _userService.GetAllUsersAsync();
            // نفترض أن User model يحتوي على Id (Guid) و UserName (string)
            var userNameMap = allUsers.ToDictionary(u => u.Id, u => u.Name);

            // ✅ PaymentsMap: BookingId -> آخر Payment (Paid)
            var allPayments = await _paymentService.GetAllPaymentsAsync();
            var paymentsMap = allPayments
                .Where(p => p.Status == "Paid")
                .GroupBy(p => p.BookingId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CreatedOn).First());

            ViewBag.PaymentsMap = paymentsMap;

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;

            if (Guid.TryParse(userIdClaim, out Guid userId))
            {
                var allBookings = await _bookingService.GetAllBookingsAsync();
                var allFines = await _fineService.GetAllFinesAsync();

                // 3. تجميع حجوزات المستخدم وإضافة SlotName و UserName
                ViewBag.MyBookings = allBookings
                    .Where(b => b.UserId == userId)
                    .OrderByDescending(b => b.StartTime)
                    .Select(b => new
                    {
                        Booking = b, // الحجز الأصلي
                        SlotName = slotNameMap.GetValueOrDefault(b.ParkingSlotId, "Unknown Slot"),
                        UserName = userNameMap.GetValueOrDefault(b.UserId, "Self")
                    })
                    .ToList();

                // 4. تجميع مخالفات المستخدم وإضافة SlotName و UserName
                ViewBag.MyFines = allFines
                    .Where(f => f.ViolatorId == userId)
                    .Select(f => new
                    {
                        Fine = f, // الغرامة الأصلية
                        SlotName = slotNameMap.GetValueOrDefault(f.ParkingSlotId, "Unknown Slot"),
                        UserName = userNameMap.GetValueOrDefault(f.ViolatorId, "Self")
                    })
                    .ToList();

                // Security sees all
                if (string.Equals(role, "Security", StringComparison.OrdinalIgnoreCase))
                {
                    // 5. تجميع جميع الحجوزات للأمن وإضافة SlotName و UserName
                    ViewBag.AllBookings = allBookings
                        .OrderByDescending(b => b.StartTime)
                        .Select(b => new
                        {
                            Booking = b, // الحجز الأصلي
                            SlotName = slotNameMap.GetValueOrDefault(b.ParkingSlotId, "Unknown Slot"),
                            UserName = userNameMap.GetValueOrDefault(b.UserId, $"ID: {b.UserId.ToString().Substring(0, 8)}...") // ✅ استخدام اسم المستخدم
                        })
                        .ToList();

                    // 6. تجميع جميع المخالفات للأمن وإضافة SlotName و UserName
                    ViewBag.AllFines = allFines
                        .OrderByDescending(f => f.CreatedOn)
                        .Select(f => new
                        {
                            Fine = f, // الغرامة الأصلية
                            SlotName = slotNameMap.GetValueOrDefault(f.ParkingSlotId, "Unknown Slot"),
                            UserName = userNameMap.GetValueOrDefault(f.ViolatorId, $"ID: {f.ViolatorId.ToString().Substring(0, 8)}...") // ✅ استخدام اسم المستخدم
                        })
                        .ToList();
                }
                else
                {
                    // يجب أن تكون الأنواع متوافقة، لذلك نستخدم object فارغة
                    ViewBag.AllBookings = Enumerable.Empty<object>();
                    ViewBag.AllFines = Enumerable.Empty<object>();
                }
            }
            else
            {
                ViewBag.MyBookings = Enumerable.Empty<object>();
                ViewBag.MyFines = Enumerable.Empty<object>();
                ViewBag.AllBookings = Enumerable.Empty<object>();
                ViewBag.AllFines = Enumerable.Empty<object>();
            }

            return View();
        }

        // =============================================
        // ADD BOOKING (من Dashboard - سلوكك القديم)
        // =============================================
        [HttpPost]
        [Authorize (Roles = "User")]
        public async Task<IActionResult> AddBooking(BookingRequest req)
        {
            try
            {
                var userId = Guid.Parse(User.Claims.First(c => c.Type == "UserId").Value);

                var start = DateTime.SpecifyKind(DateTime.Parse(req.StartTime), DateTimeKind.Local);
                var end = DateTime.SpecifyKind(DateTime.Parse(req.EndTime), DateTimeKind.Local);

                var booking = new Booking
                {
                    UserId = userId,
                    ParkingSlotId = int.Parse(req.ParkingSlotId),
                    StartTime = start,
                    EndTime = end,

                };

                await _bookingService.AddBookingAsync(booking);
                TempData["Message"] = "Booking confirmed";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        // =============================================
        // ISSUE FINE (Manual) - Security Only
        // =============================================
        [HttpPost]
        [Authorize(Roles = "Security")]
        public async Task<IActionResult> IssueFine(FineRequest req)
        {
            try
            {
                var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? "User";
                if (!string.Equals(role, "Security", StringComparison.OrdinalIgnoreCase))
                    return Forbid();

                if (!Guid.TryParse(req.BookingId, out var bookingId))
                    throw new Exception("BookingId is missing/invalid.");

                var booking = await _bookingService.GetBookingByIdAsync(bookingId);
                if (booking == null)
                    throw new Exception("Booking not found.");

                // ✅ مسموح المخالفة فقط لغير المدفوع
                // إذا بدك فقط ExpiredUnpaid:
                if (booking.Status != BookingStatus.Unpaid)
                    throw new Exception($"Cannot issue fine for booking status: {booking.Status}");

                // (بدك تسمح كمان Reserved؟ استعمل هذا بدل اللي فوق)
                // if (booking.Status != BookingStatus.ExpiredUnpaid && booking.Status != BookingStatus.Reserved)
                //       throw new Exception($"Cannot issue fine for booking status: {booking.Status}");

                // ✅ تحقق من الدفع من جدول Payments
                var payments = await _paymentService.GetAllPaymentsAsync();
                var isPaid = payments.Any(p => p.BookingId == booking.Id && p.Status == "Paid");
                if (isPaid)
                    throw new Exception("Cannot issue fine: booking already paid.");

                // ✅ منع تكرار المخالفة لنفس الحجز ونفس السبب
                var allFines = await _fineService.GetAllFinesAsync();
                var alreadyHasFine = allFines.Any(f =>
                    f.ViolatorId == booking.UserId &&
                    f.ParkingSlotId == booking.ParkingSlotId &&
                    f.Reason == (string.IsNullOrWhiteSpace(req.Reason) ? "Expired booking without payment" : req.Reason));

                if (alreadyHasFine)
                    throw new Exception("Fine already issued for this booking.");

                await _fineService.AddFineAsync(
                    booking.ParkingSlotId,
                    booking.UserId,
                    string.IsNullOrWhiteSpace(req.Reason) ? "Expired booking without payment" : req.Reason,
                    decimal.Parse(req.Amount),
                    req.PlateNumber
                );

                TempData["Message"] = "Fine issued ✅";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }


        // =============================================
        // ✅ الأمن: إذا المستخدم ما دفع وخلص الوقت -> ExpiredUnpaid -> مخالفة
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckUnpaidExpiredAndIssueFines()
        {
            try
            {
                var role = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value ?? "User";
                if (!string.Equals(role, "Security", StringComparison.OrdinalIgnoreCase))
                    return Forbid();

                // 1) حدث الحالات أولاً (Reserved -> ExpiredUnpaid / Active -> Completed)
                await _bookingService.AutoExpireBookingsAsync();

                var allBookings = (await _bookingService.GetAllBookingsAsync()).ToList();
                var allFines = (await _fineService.GetAllFinesAsync()).ToList();
                var payments = (await _paymentService.GetAllPaymentsAsync()).ToList();

                var paidBookingIds = payments
                    .Where(p => p.Status == "Paid")
                    .Select(p => p.BookingId)
                    .ToHashSet();

                var targets = allBookings
                    .Where(b => b.Status == BookingStatus.Unpaid)
                    .ToList();

                int issued = 0, skippedPaid = 0, skippedDup = 0;

                foreach (var b in targets)
                {
                    // ✅ إذا عليه Payment Paid لا تطلع مخالفة
                    if (paidBookingIds.Contains(b.Id))
                    {
                        skippedPaid++;
                        continue;
                    }

                    // ✅ Reason فريد لكل Booking
                    var reason = $"Expired booking without payment | Booking:{b.Id}";

                    // ✅ Duplicate check صار على نفس الـ Booking (عن طريق reason)
                    var alreadyHasFine = allFines.Any(f =>
                        f.ViolatorId == b.UserId &&
                        f.ParkingSlotId == b.ParkingSlotId &&
                        f.Reason == reason);

                    if (alreadyHasFine)
                    {
                        skippedDup++;
                        continue;
                    }

                    await _fineService.AddFineAsync(
                        b.ParkingSlotId,
                        b.UserId,
                        reason,
                        b.TotalPrice,
                        plateNumber: null
                    );

                    issued++;
                }

                TempData["Message"] =
                    $"Found {targets.Count} ExpiredUnpaid, issued {issued} fines. SkippedPaid={skippedPaid}, SkippedDuplicate={skippedDup}.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> GetParkingSlots()
        {
            var slots = await _slotService.GetAllSlotsAsync();
            return Json(slots.Select(s => new
            {
                s.Id,
                s.Name,
                s.IsAvailable
            }));
        }

        public class BookingRequest
        {
            public string ParkingSlotId { get; set; }
            public string StartTime { get; set; }
            public string EndTime { get; set; }
        }

        public class FineRequest
        {
            public string BookingId { get; set; }    
            public string ParkingSlotId { get; set; }
            public string PlateNumber { get; set; }
            public string Reason { get; set; }
            public string Amount { get; set; }
        }
    }
}