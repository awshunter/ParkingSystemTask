//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.SignalR;
//using ParkingSystem.BLL.Services;
//using ParkingSystem.DAL.Models;

//namespace ParkingSystem.Controllers
//{
//    [Authorize]
//    public class PaymentController : Controller
//    {
//        private readonly IBookingService _bookingService;
//        private readonly IParkingSlotService _slotService;

        

//        public async Task<IActionResult> Pay(Guid id)
//        {
//            var booking = await _bookingService.GetBookingByIdAsync(id);
            
//            if (booking == null)
//                return NotFound();

//            return View(booking);
//        }
        

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Confirm(Guid id)
//        {
//            var booking = await _bookingService.GetBookingByIdAsync(id);

//            if (booking == null)
//                return NotFound();

//            // mark as paid
//            //booking.PaymentStatus = PaymentStatus.Paid;

//            await _bookingService.UpdateBookingAsync(booking);

//            // mark slot unavailable until booking end
//            //await _slotService.SetAvailability(booking.ParkingSlotId, false);

//            TempData["Message"] = "Payment successful! Booking activated.";

//            return RedirectToAction("Index", "Dashboard");
//        }
//    }
//}
