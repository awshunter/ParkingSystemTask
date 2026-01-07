using Microsoft.AspNetCore.Mvc;
using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.Repositories;


namespace ParkingSystem.Controllers
{
    public class ParkingSlotsController : Controller
    {
        private readonly IRepository<ParkingSlot> _slotRepo;
        private readonly IRepository<Booking> _bookingRepo;

        public ParkingSlotsController(IRepository<ParkingSlot> slotRepo, IRepository<Booking> bookingRepo)
        {
            _slotRepo = slotRepo;
            _bookingRepo = bookingRepo;
        }

        public async Task<IActionResult> Index()
        {
            var slots = await _slotRepo.GetAllAsync();
            return View(slots);
        }

        public async Task<IActionResult> Book(Guid id)
        {
            var slot = await _slotRepo.GetByIdAsync(id);
            if (slot == null) return NotFound();

            return View(slot);
        }
    }
}
