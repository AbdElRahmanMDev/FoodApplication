using Microsoft.AspNetCore.Http;

namespace Application.Common.Errors
{
    public class RecipeError
    {
        public static readonly Error RecipeNotFound = new Error("RecipeNotFound", "Recipe not found", StatusCodes.Status404NotFound);

        public static readonly Error InvalidInput = new Error("Recipe.InvalidInput", "The input provided for the recipe is invalid.", StatusCodes.Status400BadRequest);
        public static readonly Error RecipeAlreadyExist = new Error("Recipe.AlreadyExist", "The recipe already exist.", StatusCodes.Status400BadRequest);


    }

}
