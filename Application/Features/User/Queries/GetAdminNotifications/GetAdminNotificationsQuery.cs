using Application.Common.Errors;
using Application.Common.Results;
using Application.DTOs.User;
using Domain.Entities;
using Mapster;
using MediatR;
using Restaurants.Domain.Repositories.GenericRepository;

namespace Application.CQRS.User.Queries.GetAdminNotifications
{
    public record GetAdminNotificationsQuery(Guid adminId) : IRequest<RequestResult<List<UserNotication>>>;

    public class GetAdminNotificationsQueryHandler : IRequestHandler<GetAdminNotificationsQuery, RequestResult<List<UserNotication>>>
    {
        private readonly IGenericRepository<Notification> _notificationRepository;
        public GetAdminNotificationsQueryHandler(IGenericRepository<Notification> notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }



        public Task<RequestResult<List<UserNotication>>> Handle(GetAdminNotificationsQuery request, CancellationToken cancellationToken)
        {
            var notifications = _notificationRepository
             .Get(x => x.UserId == request.adminId && x.IsRead == false)
             .ProjectToType<DTOs.User.UserNotication>(TypeAdapterConfig.GlobalSettings)
             .ToList();

            // Check if there are any notifications
            if (notifications == null || !notifications.Any())
            {
                return Task.FromResult(
                    RequestResult<List<UserNotication>>.Failure(
                        NotificationError.NotificationNotFound,
                        "No notifications found for this admin."
                    )
                );
            }

            // Return success result
            return Task.FromResult(
                RequestResult<List<UserNotication>>.Success(
                    notifications,
                    "Admin notifications retrieved successfully."
                )
            );


        }
    }



}
