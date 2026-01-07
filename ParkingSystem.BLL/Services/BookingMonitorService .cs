using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ParkingSystem.BLL.Services;

public class BookingMonitorService : BackgroundService
{
    private readonly IServiceProvider _sp;

    public BookingMonitorService(IServiceProvider sp)
    {
        _sp = sp;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _sp.CreateScope();
            var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

            await bookingService.AutoExpireBookingsAsync();        // ينهي الحجز ويرجع السلوط
            await bookingService.NotifyNearExpiryAsync(5);         // قبل 5 دقائق

            await Task.Delay(10000, stoppingToken);
        }
    }
}
