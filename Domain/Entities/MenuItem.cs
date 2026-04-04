namespace Domain.Entities
{
    public class MenuItem : BaseEntity
    {
        // Dish data
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        // Grouping
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        // Optional grouping without join
        public string? MenuName { get; set; }  // "Breakfast", "Lunch", ...

        // Selling data
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? Notes { get; set; }     // "spicy", "limited offer"
    }
}
