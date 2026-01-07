namespace ParkingSystem.BLL.Services
{
    public interface INotificationService
    {
        Task SendBookingExpiring(Guid userId, int slotId, int minutesLeft);
        Task SendBookingExpired(Guid userId, int slotId);
        Task SendFineIssued(Guid userId, int slotId, decimal amount, string reason);

        // لو ما عندك userId (مخالفة يدوي مثلا)
        Task Broadcast(string title, string message);
    }
}
