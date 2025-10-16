namespace Domain.Entities
{
    //Represents a branch-specific listing of a product — defines price and status.
    public class MenuItem : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public Guid? MenuId { get; set; }
        public Menu Menu { get; set; }

        public Guid BranchId { get; set; }
        public Branch Branch { get; set; }

        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;

        public string Notes { get; set; } // optional (e.g., “spicy”, “limited offer”)
    }
}
