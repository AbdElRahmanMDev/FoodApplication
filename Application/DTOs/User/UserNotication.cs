using Domain.Entities.Common;

namespace Application.DTOs.User
{
    public class UserNotication
    {
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public NotificationType Type { get; set; }

    }
}
