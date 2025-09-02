using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Recipe : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }
        public string Ingredients { get; set; }
        public string Instructions { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<RecipeCategory> RecipeCategories { get; set; }
        public ICollection<Favorite> Favorites { get; set; }
    }
}
