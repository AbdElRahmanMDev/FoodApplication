using Microsoft.AspNetCore.Http;

namespace Application.Common.Errors
{
    public class NotificationError
    {
        public readonly static Error NotificationNotFound = new Error("Notification.NotFound", "Notification not found", StatusCodes.Status404NotFound);
    }
}
