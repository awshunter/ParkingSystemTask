using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingSystem.BLL.Services;
using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.utility;
using System;
using System.Linq;
using System.Threading.Tasks;

[Authorize]
public class BookingController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IParkingSlotService _slotService;
    private readonly IPaymentService _paymentService;

    public BookingController(
        IBookingService bookingService,
        IParkingSlotService slotService,
        IPaymentService paymentService)
    {
        _bookingService = bookingService;
        _slotService = slotService;
        _paymentService = paymentService;
    }

    // GET: /Booking/Create?slotId=1
    public async Task<IActionResult> Create(int slotId)
    {
        var slot = await _slotService.GetSlotByIdAsync(slotId);
        if (slot == null) return NotFound();

        ViewBag.Slot = slot;
        return View();
    }

    // POST: /Booking/CreateBooking
    // - submitAction=reserve => يحفظ Booking Reserved ويرجع Dashboard
    // - submitAction=pay     => يعرض Payment Preview
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBooking(int slotId, DateTime StartTime, DateTime EndTime, string submitAction)
    {
        try
        {
            StartTime = DateTime.SpecifyKind(StartTime, DateTimeKind.Local);
            EndTime = DateTime.SpecifyKind(EndTime, DateTimeKind.Local);

            if (EndTime <= StartTime)
            {
                TempData["Error"] = "End time must be after start.";
                return RedirectToAction("Create", new { slotId });
            }

            var slot = await _slotService.GetSlotByIdAsync(slotId);
            if (slot == null) return NotFound();

            var userId = Guid.Parse(User.Claims.First(c => c.Type == "UserId").Value);

            var hours = (EndTime - StartTime).TotalHours;
            var price = (decimal)Math.Ceiling(hours) * 5m;

            // ✅ Reserve بدون دفع: خزّن بالحال
            if (string.Equals(submitAction, "reserve", StringComparison.OrdinalIgnoreCase))
            {
                var booking = new Booking
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ParkingSlotId = slotId,
                    StartTime = StartTime,
                    EndTime = EndTime,
                    TotalPrice = price,
                    Status = BookingStatus.Reserved,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = userId.ToString()
                };

                await _bookingService.AddBookingAsync(booking);

                TempData["Message"] = "Booking reserved بدون دفع ✅";
                return RedirectToAction("Index", "Dashboard");
            }

            // ✅ Pay: اعرض صفحة الدفع
            ViewBag.Mode = "new";
            ViewBag.Slot = slot;
            ViewBag.SlotId = slotId;
            ViewBag.Start = StartTime;
            ViewBag.End = EndTime;
            ViewBag.Price = price;
            ViewBag.BookingId = null;

            return View("Payment");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Create", new { slotId });
        }
    }

    // GET: /Booking/PayReserved?bookingId=GUID
    // يفتح Payment لحجز Reserved/ExpiredUnpaid موجود
    [HttpGet]
    public async Task<IActionResult> PayReserved(Guid bookingId)
    {
        var booking = await _bookingService.GetBookingByIdAsync(bookingId);
        if (booking == null) return NotFound();

        // ✅ اسمها PayReserved بس فعليًا ندعم Reserved + ExpiredUnpaid
        if (booking.Status != BookingStatus.Reserved && booking.Status != BookingStatus.Unpaid)
        {
            TempData["Error"] = $"This booking cannot be paid. Current status: {booking.Status}";
            return RedirectToAction("Index", "Dashboard");
        }

        // ✅ منع الدفع لو مدفوع أصلاً
        var allPayments = await _paymentService.GetAllPaymentsAsync();
        var alreadyPaid = allPayments.Any(p => p.BookingId == booking.Id && p.Status == "Paid");
        if (alreadyPaid)
        {
            TempData["Message"] = "This booking is already paid ✅";
            return RedirectToAction("Index", "Dashboard");
        }

        var slot = await _slotService.GetSlotByIdAsync(booking.ParkingSlotId);
        ViewBag.Slot = slot;

        ViewBag.Mode = "payReserved";
        ViewBag.SlotId = booking.ParkingSlotId;
        ViewBag.Start = booking.StartTime;
        ViewBag.End = booking.EndTime;
        ViewBag.Price = booking.TotalPrice;
        ViewBag.BookingId = booking.Id;

        return View("Payment");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmPayment(
        int slotId,
        DateTime StartTime,
        DateTime EndTime,
        decimal price,
        Guid? bookingId,
        string mode,
        string? method)
    {
        try
        {
            method = string.IsNullOrWhiteSpace(method) ? "Cash" : method;

            var userId = Guid.Parse(User.Claims.First(c => c.Type == "UserId").Value);

            StartTime = DateTime.SpecifyKind(StartTime, DateTimeKind.Local);
            EndTime = DateTime.SpecifyKind(EndTime, DateTimeKind.Local);

            // =========================
            // 1) Pay for Existing Booking (Reserved / ExpiredUnpaid)
            // =========================
            if (string.Equals(mode, "payReserved", StringComparison.OrdinalIgnoreCase))
            {
                if (!bookingId.HasValue)
                    throw new Exception("bookingId is missing for payReserved.");

                var booking = await _bookingService.GetBookingByIdAsync(bookingId.Value);
                if (booking == null) return NotFound();

                // ✅ ندعم الدفع للحجز Reserved أو ExpiredUnpaid
                if (booking.Status != BookingStatus.Reserved && booking.Status != BookingStatus.Unpaid)
                    throw new Exception($"This booking is not payable. Status: {booking.Status}");

                // ✅ منع الدفع مرتين
                var allPayments = await _paymentService.GetAllPaymentsAsync();
                var alreadyPaid = allPayments.Any(p => p.BookingId == booking.Id && p.Status == "Paid");
                if (alreadyPaid)
                    throw new Exception("This booking is already paid.");

                // ✅ إذا الوقت خلص -> Completed، إذا لسه ضمن الوقت -> Active
                var now = DateTime.Now;
                var endLocal = DateTime.SpecifyKind(booking.EndTime, DateTimeKind.Local);

                booking.Status = (now >= endLocal) ? BookingStatus.Completed : BookingStatus.Active;
                booking.UpdatedOn = DateTime.UtcNow;
                booking.UpdatedBy = userId.ToString();

                await _bookingService.UpdateBookingAsync(booking);

                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    BookingId = booking.Id,
                    UserId = userId,
                    Amount = booking.TotalPrice, // ✅ استخدم سعر الحجز المخزن
                    Method = method,
                    Status = "Paid",
                    TransactionRef = Guid.NewGuid().ToString("N")[..8],
                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow
                };

                await _paymentService.AddPaymentAsync(payment);

                TempData["Message"] = "Payment saved successfully! ✅";
                return RedirectToAction("Index", "Dashboard");
            }

            Booking bookingToPay;

            // =========================
            // 2) Extend Booking (existing)
            // =========================
            if (string.Equals(mode, "extend", StringComparison.OrdinalIgnoreCase) && bookingId.HasValue)
            {
                bookingToPay = await _bookingService.GetBookingByIdAsync(bookingId.Value);
                if (bookingToPay == null) return NotFound();

                bookingToPay.EndTime = EndTime;
                bookingToPay.UpdatedOn = DateTime.UtcNow;
                bookingToPay.UpdatedBy = userId.ToString();

                await _bookingService.UpdateBookingAsync(bookingToPay);
            }
            else
            {
                // =========================
                // 3) New Booking + Pay
                // =========================
                bookingToPay = new Booking
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ParkingSlotId = slotId,
                    StartTime = StartTime,
                    EndTime = EndTime,
                    TotalPrice = price,
                    Status = BookingStatus.Active,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = userId.ToString()
                };

                await _bookingService.AddBookingAsync(bookingToPay);
            }

            // ✅ منع تكرار الدفع لنفس الحجز (احتياطي)
            var paymentsAll = await _paymentService.GetAllPaymentsAsync();
            if (paymentsAll.Any(p => p.BookingId == bookingToPay.Id && p.Status == "Paid"))
                throw new Exception("This booking is already paid.");

            // سجل الدفع
            var pay = new Payment
            {
                Id = Guid.NewGuid(),
                BookingId = bookingToPay.Id,
                UserId = userId,
                Amount = price,
                Method = method,
                Status = "Paid",
                TransactionRef = Guid.NewGuid().ToString("N")[..8],
                CreatedBy = userId,
                CreatedOn = DateTime.UtcNow
            };

            await _paymentService.AddPaymentAsync(pay);

            TempData["Message"] = "Payment saved successfully!";
            return RedirectToAction("Index", "Dashboard");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
