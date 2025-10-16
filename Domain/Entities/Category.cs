using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    // Represents the food category (Pizza, Drinks, Desserts, etc.).
    public class Category : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string Description { get; set; }

        public ICollection<Product> Products { get; set; }

    }
}
