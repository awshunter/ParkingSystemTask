namespace ParkingSystem.Models
{
    public class PaymentDTO
    {
        public Guid BookingId { get; set; }
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidOn { get; set; }
    }
}
