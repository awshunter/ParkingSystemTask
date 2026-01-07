using Microsoft.AspNetCore.SignalR;
using ParkingSystem.Hubs;

namespace ParkingSystem.BLL.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hub;

        public NotificationService(IHubContext<NotificationHub> hub)
        {
            _hub = hub;
        }

        public Task SendBookingExpiring(Guid userId, int slotId, int minutesLeft)
        {
            return _hub.Clients.Group($"user-{userId}")
                .SendAsync("BookingExpiring", new
                {
                    slotId,
                    minutesLeft,
                    message = $"⏳ Your booking for slot {slotId} will expire in {minutesLeft} minutes."
                });
        }

        public Task SendBookingExpired(Guid userId, int slotId)
        {
            return _hub.Clients.Group($"user-{userId}")
                .SendAsync("BookingExpired", new
                {
                    slotId,
                    message = $"✅ Your booking for slot {slotId} has expired."
                });
        }

        public Task SendFineIssued(Guid userId, int slotId, decimal amount, string reason)
        {
            return _hub.Clients.Group($"user-{userId}")
                .SendAsync("FineIssued", new
                {
                    slotId,
                    amount,
                    reason,
                    message = $"🚨 Fine issued on slot {slotId}. Amount: {amount} JD. Reason: {reason}"
                });
        }

        public Task Broadcast(string title, string message)
        {
            return _hub.Clients.All.SendAsync("Broadcast", new { title, message });
        }
    }
}
