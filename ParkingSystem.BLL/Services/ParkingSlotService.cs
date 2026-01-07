using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingSystem.BLL.Services
{
    public class ParkingSlotService : IParkingSlotService
    {
        private readonly IRepository<ParkingSlot> _slotRepo;

        public ParkingSlotService(IRepository<ParkingSlot> slotRepo)
        {
            _slotRepo = slotRepo;
        }

        public async Task AddSlotAsync(ParkingSlot slot)
        {
            // مثال: تحقق من عدم وجود Slot بنفس الاسم
            var existing = (await _slotRepo.FindAsync(s => s.Name == slot.Name)).FirstOrDefault();
            if (existing != null)
                throw new Exception("Parking Slot with this name already exists.");

            await _slotRepo.AddAsync(slot);
        }

        public async Task DeleteSlotAsync(int id)
        {
            var slot = await _slotRepo.GetByIdAsync(id);
            if (slot != null)
                await _slotRepo.DeleteAsync(slot);
        }

        public async Task<IEnumerable<ParkingSlot>> GetAllSlotsAsync()
        {
            return await _slotRepo.GetAllAsync();
        }

        public async Task<ParkingSlot> GetSlotByIdAsync(int id)
        {
            return await _slotRepo.GetByIdAsync(id);
        }

        public async Task UpdateSlotAsync(ParkingSlot slot)
        {
            await _slotRepo.UpdateAsync(slot);
        }

        // مثال Business Logic إضافي
        public async Task<bool> IsSlotAvailableAsync(int slotId)
        {
            var slot = await _slotRepo.GetByIdAsync(slotId);
            return slot != null && slot.IsAvailable;
        }
    }
}
