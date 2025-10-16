using Microsoft.AspNetCore.Http;

namespace Application.Common.Errors
{
    public class RoleError
    {
        public static readonly Error RoleNotFound =
           new("Role.NotFound", "Role is Not Found", StatusCodes.Status404NotFound);

        public static readonly Error InvalidInput =
            new("Role.InvalidInput", "Invalid Input", StatusCodes.Status404NotFound);
    }
}
