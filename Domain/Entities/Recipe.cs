namespace Domain.Entities
{
    public class Recipe : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public List<string> Ingredients { get; set; } = new();   // e.g. ["Tomato Sauce", "Cheese", "Dough"]
        public string Instructions { get; set; }                 // Optional text
        public TimeSpan? PreparationTime { get; set; }


    }
}
