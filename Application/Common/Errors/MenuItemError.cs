using Microsoft.AspNetCore.Http;

namespace Application.Common.Errors
{
    public static class MenuItemError
    {
        public static readonly Error NotFound =
            new("MenuItem.NotFound", "MenueItem is Not Found", StatusCodes.Status404NotFound);

    }
}
