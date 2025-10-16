namespace Application.DTOs.User
{
    public record UserLoginDto(
      string? email,
      string UserName,
      string RoleName,
      string Token,
      int ExpireIn
      );
}
