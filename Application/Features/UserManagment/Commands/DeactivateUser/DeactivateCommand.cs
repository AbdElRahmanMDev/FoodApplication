using Application.Common.Errors;
using Application.Common.Results;
using MediatR;
using Restaurants.Domain.Repositories.GenericRepository;

namespace Application.Features.Auth.Commands.DeactivateUser
{
    public record DeactivateCommand(Guid Id) : IRequest<Result<bool>>;

    public class DeactivateCommandHandler : IRequestHandler<DeactivateCommand, Result<bool>>
    {
        private readonly IGenericRepository<Domain.Entities.User> _repository; // Replace with your actual repository type>


        public DeactivateCommandHandler(IGenericRepository<Domain.Entities.User> repository)
        {
            _repository = repository;
        }
        public async Task<Result<bool>> Handle(DeactivateCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(request.Id);
            if (user is null)
            {
                return Result.Failure<bool>(UserError.UserNotFound, "User not Found");
            }

            user.IsDeleted = true;

            _repository.SaveIncluded(user, nameof(Domain.Entities.User.IsDeleted));
            await _repository.SaveChangesAsync();


            return Result<bool>.Success(true);
        }
    }

}
