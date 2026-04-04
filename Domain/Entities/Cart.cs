namespace Domain.Entities
{
    //Represent Temporary “basket” for a customer before checkout.
    public class Cart : BaseEntity
    {
        public Guid UserId { get; set; }         // Customer only
        public User User { get; set; }

        public ICollection<CartItem> Items { get; set; }


        public decimal TotalAmount { get; set; } // Auto-calculated (sum of items)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
