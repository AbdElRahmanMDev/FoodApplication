using Domain.Entities;
using Domain.Entities.Common;

namespace Application.Interfaces
{
    public interface INotificationService
    {
        Task<Notification> CreateNotificationAsync(Notification notification);
        Task SendNotificationAsync(Guid userId, string title, string message, NotificationType type);
    }
}
