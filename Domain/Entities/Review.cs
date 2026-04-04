namespace Domain.Entities
{
    public class Review : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;

        public Guid? DriverId { get; set; }
        public DeliveryDriver? Driver { get; set; }   // ✅ nullable

        public int Rating { get; set; }               // 1..5
        public string? Comment { get; set; }

    }
}
