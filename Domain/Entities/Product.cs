namespace Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }

        public Guid CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<MenuItem> MenuItems { get; set; }
        public ICollection<Recipe> Recipes { get; set; }

    }
}
