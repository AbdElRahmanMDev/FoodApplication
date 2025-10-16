namespace Application.DTOs.Recipe
{
    public class CreateRecipeDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }
        public string Ingredients { get; set; }
        public string Instructions { get; set; }

        public Guid UserId { get; set; }

    }
}
