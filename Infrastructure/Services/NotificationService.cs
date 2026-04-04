using Application.Interfaces;
using Domain.Entities;
using Domain.Entities.Common;
using Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using Restaurants.Domain.Repositories.GenericRepository;

namespace Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IGenericRepository<Notification> _notificationRepository;
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(IGenericRepository<Notification> notificationRepository, IHubContext<NotificationHub> hubContext)
        {
            _notificationRepository = notificationRepository;
            _hubContext = hubContext;

        }

        public async Task<Notification> CreateNotificationAsync(Notification notification)
        {
            await _notificationRepository.AddAsync(notification);
            await _notificationRepository.SaveChangesAsync();

            return notification;
        }

        public async Task SendNotificationAsync(Guid userId, string title, string message, NotificationType type)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                IsRead = false
            };
            await CreateNotificationAsync(notification);

            // 2. Send real-time notification
            await _hubContext.Clients.Group(userId.ToString())
                .SendAsync("ReceiveNotification", title, message, type.ToString());
        }
    }
}
