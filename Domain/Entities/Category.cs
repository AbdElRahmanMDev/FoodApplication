namespace Domain.Entities
{
    // Represents the food category (Pizza, Drinks, Desserts, etc.).
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();

    }
}
