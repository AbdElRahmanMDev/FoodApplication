namespace Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;

        public Guid MenuItemId { get; set; }              // reference (optional but useful)
        public MenuItem MenuItem { get; set; } = default!;

        public string ItemName { get; set; } = string.Empty; // snapshot
        public decimal UnitPrice { get; set; }               // snapshot

        public int Quantity { get; set; }

        public decimal Subtotal => Quantity * UnitPrice;
    }
}
