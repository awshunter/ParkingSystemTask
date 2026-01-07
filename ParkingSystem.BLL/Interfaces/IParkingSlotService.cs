using ParkingSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingSystem.BLL.Services
{
    public interface IParkingSlotService
    {
        Task<IEnumerable<ParkingSlot>> GetAllSlotsAsync();
        Task<ParkingSlot> GetSlotByIdAsync(int id);
        Task AddSlotAsync(ParkingSlot slot);
        Task UpdateSlotAsync(ParkingSlot slot);
        Task DeleteSlotAsync(int id);
    }
}
