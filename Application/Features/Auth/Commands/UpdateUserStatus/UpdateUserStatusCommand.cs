using Application.Common.Errors;
using Application.Common.Results;
using Domain.Entities.Common;
using MediatR;
using Restaurants.Domain.Repositories.GenericRepository;

namespace Application.Features.Auth.Commands.UpdateUserStatus
{
    public record UpdateUserStatusCommand(Guid UserId,
    UserStatus Status,
    Guid? RoleId = null) : IRequest<RequestResult<bool>>;

    public class UpdateUserStatusCommandHandler : IRequestHandler<UpdateUserStatusCommand, RequestResult<bool>>
    {
        private readonly IGenericRepository<Domain.Entities.User> _userRepository;

        public UpdateUserStatusCommandHandler(IGenericRepository<Domain.Entities.User> userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<RequestResult<bool>> Handle(UpdateUserStatusCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
                return RequestResult<bool>.Failure(UserError.UserNotFound, "User not found.");

            if (user.Status != UserStatus.Pending)
                return RequestResult<bool>.Failure(UserError.UserAlreadyProcessed, "User has already been processed.");



            user.Status = request.Status;
            if (request.RoleId.HasValue)
                user.RoleId = request.RoleId.Value;

            _userRepository.SaveIncluded(user, nameof(Domain.Entities.User.Status), nameof(Domain.Entities.User.RoleId));
            await _userRepository.SaveChangesAsync();

            return RequestResult<bool>.Success(true);
        }
    }

}
