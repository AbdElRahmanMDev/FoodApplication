using Application.Common.Errors;
using Application.Common.Results;
using Application.Common.User;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Restaurants.Domain.Repositories.GenericRepository;

namespace Application.Features.Auth.Commands.AssignRole
{
    public record AssignRoleCommand(Guid UserId, Guid RoleId) : IRequest<Result<bool>>;

    public class AssignRoleCommandValidator : AbstractValidator<AssignRoleCommand>
    {
        public AssignRoleCommandValidator()
        {
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.RoleId).NotEmpty();
        }
    }
    public class AssignRoleCommandHandler :
        BaseRequestHandler<AssignRoleCommand, bool>
    {
        private readonly IValidator<AssignRoleCommand> _validator;
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<Role> _roleRepository;

        public AssignRoleCommandHandler(IValidator<AssignRoleCommand> validator, IGenericRepository<User> userRepository, IGenericRepository<Role> roleRepository, UserState userState) : base(validator, userState)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }


        protected override async Task<Result<bool>> HandleValidatedAsync(AssignRoleCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user is null)
                return Result.Failure<bool>(UserError.UserNotFound, "User Not Found");

            var Role = await _roleRepository.GetByIdAsync(request.RoleId);
            if (Role is null)
                return Result.Failure<bool>(RoleError.RoleNotFound, "Role Not Found");


            user.RoleId = request.RoleId;

            _userRepository.SaveIncluded(user, nameof(User.RoleId));
            await _userRepository.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
    }


}
