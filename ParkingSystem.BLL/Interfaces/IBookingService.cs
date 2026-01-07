using ParkingSystem.DAL.Models;

namespace ParkingSystem.BLL.Services
{
    public interface IBookingService
    {
        Task AddBookingAsync(Booking booking);
        Task<Booking?> GetActiveBookingForUserSlotAsync(Guid userId, int slotId);

        Task UpdateBookingAsync(Booking booking);
        Task DeleteBookingAsync(Guid id);

        Task<IEnumerable<Booking>> GetAllBookingsAsync();
        Task<Booking> GetBookingByIdAsync(Guid id);

        Task AutoExpireBookingsAsync(); // مهم جداً

        Task NotifyNearExpiryAsync(int minutesBefore);

    }
}
