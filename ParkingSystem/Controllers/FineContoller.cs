using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParkingSystem.BLL.Services;
using System;

namespace ParkingSystem.Controllers
{
    [Authorize(Roles = "Security")]
    public class FineController : Controller
    {
        private readonly IFineService _fineService;

        public FineController(IFineService fineService)
        {
            _fineService = fineService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Overstay(int slotId, decimal amount)
        {
            try
            {
                await _fineService.IssueOverstayFineAsync(slotId, amount);
                TempData["Message"] = "✅ Overstay fine issued.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unpaid(Guid bookingId, decimal amount)
        {
            try
            {
                await _fineService.IssueUnpaidFineAsync(bookingId, amount);
                TempData["Message"] = "✅ Unpaid fine issued.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index", "Dashboard");
        }
    }
}
