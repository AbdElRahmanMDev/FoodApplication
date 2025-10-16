using Application.Common.User;
using System.Security.Claims;

namespace FoodApplication.Middlewares
{
    public class UserStateInitializerMiddleware
    {

        private readonly RequestDelegate _next;

        public UserStateInitializerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, UserState userState)
        {
            var principal = context.User;
            if (principal?.Identity?.IsAuthenticated == true)
            {
                userState.IsAuthenticated = true;

                // Extract claims safely
                var idClaim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
                if (Guid.TryParse(idClaim, out var userId))
                    userState.Id = userId;

                userState.Email = principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
                userState.RoleName = principal.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
                userState.UserStatus = principal.FindFirstValue("status") ?? string.Empty;
                userState.UserName = principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

            }

            await _next(context);
        }
    }
}
