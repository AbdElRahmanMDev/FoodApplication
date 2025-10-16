namespace Application.DTOs.User
{
    public record UserDataDto(Guid Id, string Username, string Email, string RoleName, string Status, string Password);

}
