namespace FoodApplication.ViewModels.Recipe
{
    public record CreateRecipeResponseViewModel(Guid Id, string Title, string Description, string Ingredients, string Instructions);

}
