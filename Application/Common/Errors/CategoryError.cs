using Microsoft.AspNetCore.Http;

namespace Application.Common.Errors
{
    public class CategoryError
    {
        public static readonly Error NotFound =
            new("Category.NotFound", "The specified category was not found.", StatusCodes.Status404NotFound);

        public static readonly Error InValidInput =
            new Error("Category.InValidInput", "The input provided for the category is invalid.", StatusCodes.Status400BadRequest);

        public static readonly Error CategoryAlreadyExist =
            new Error("Category.AlreadyExist", "The category already exist.", StatusCodes.Status400BadRequest);
        public static readonly Error CategoryNotFound =
            new Error("Category.NotFound", "The specified category was not found.", StatusCodes.Status404NotFound);
    }
}
