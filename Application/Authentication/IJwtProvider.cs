using Application.DTOs.User;

namespace Application.Authentication
{
    public interface IJwtProvider
    {
        public (string token, int expiresIn) GenerateToken(UserDataDto user);

    }
}
