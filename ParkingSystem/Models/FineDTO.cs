namespace ParkingSystem.Models
{
    public class FineDTO
    {

        public Guid Id { get; set; }
        public Guid ParkingSlotId { get; set; }
        public string ParkingSlotName { get; set; }
        public Guid ViolatorId { get; set; }
        public string Reason { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
