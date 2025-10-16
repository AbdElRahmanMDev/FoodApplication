namespace Domain.Entities
{
    public class Review : BaseEntity
    {
        public Guid UserId { get; set; }         // Who wrote the review (customer)
        public User User { get; set; }

        public Guid OrderId { get; set; }
        public Order Order { get; set; }

        public Guid? DriverId { get; set; }      // Optional: review the driver too
        public DeliveryDriver Driver { get; set; }

        public int Rating { get; set; }          // 1–5 stars
        public string Comment { get; set; }

    }
}
