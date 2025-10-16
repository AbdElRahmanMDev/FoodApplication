namespace Domain.Entities
{

    //Represents the confirmed, paid (or pending) purchase.
    public class Order : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; }

        public Guid BranchId { get; set; }
        public Branch Branch { get; set; }

        public ICollection<OrderItem> Items { get; set; }

        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }   // e.g. "Cash", "CreditCard"
        public string Status { get; set; }          // Pending, Preparing, OnTheWay, Delivered, Canceled

        public Guid DeliveryAddressId { get; set; }
        public Address DeliveryAddress { get; set; }

    }
}
