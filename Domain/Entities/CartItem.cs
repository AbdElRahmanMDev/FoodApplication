namespace Domain.Entities
{
    //Represent Each item the user adds to their cart.
    public class CartItem : BaseEntity
    {
        public Guid CartId { get; set; }
        public Cart Cart { get; set; }

        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; }   // The actual branch-specific food item

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }   // Copied from MenuItem at add time
        public decimal Subtotal => Quantity * UnitPrice;
    }
}
