
using Application.Authentication;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Authentication;

internal class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }


    public Guid UserId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user is null || user?.Identity?.IsAuthenticated != true)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");

            }

            var usercalims = user.FindFirst(ClaimTypes.NameIdentifier)
                   ?? user.FindFirst("sub");

            if (usercalims is null)
                throw new UnauthorizedAccessException("User ID claim not found.");

            return Guid.Parse(usercalims.Value);
        }
    }
}
