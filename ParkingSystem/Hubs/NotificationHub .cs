using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ParkingSystem.Hubs
{
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            // جرّب يجيب UserId من أكثر من مكان
            var userId =
                Context.User?.FindFirst("UserId")?.Value ??
                Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                Context.User?.FindFirst(ClaimTypes.Name)?.Value;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
            }

            await base.OnConnectedAsync();
        }

        // ✅ Test ping من المتصفح
        public Task Ping()
        {
            return Clients.Caller.SendAsync("Broadcast", new
            {
                title = "SignalR",
                message = "✅ Ping received from server"
            });
        }
    }
}
