using ParkingSystem.DAL.Models;

namespace ParkingSystem.BLL.Services
{
    public interface IFineService
    {
        Task AddFineAsync(int slotId, Guid violatorId, string reason, decimal amount, string? plateNumber = null);

        // حالات جاهزة للأمن
        Task IssueOverstayFineAsync(int slotId, decimal amount, string? plateNumber = null);
        Task IssueUnpaidFineAsync(Guid bookingId, decimal amount, string? plateNumber = null);

        Task<IEnumerable<Fine>> GetAllFinesAsync();
    }
}
