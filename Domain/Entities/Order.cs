namespace Domain.Entities
{

    //Represents the confirmed, paid (or pending) purchase.
    public class Order : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";

        public Guid DeliveryAddressId { get; set; }
        public Address DeliveryAddress { get; set; } = default!;
    }
}
