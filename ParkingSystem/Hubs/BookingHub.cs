using Microsoft.AspNetCore.SignalR;


namespace ParkingSystem.Hubs
{
    public class BookingHub : Hub
    {
        public async Task NotifySlotReleased(int slotId)
        {
            await Clients.All.SendAsync("SlotReleased", slotId);
        }
    }
}
