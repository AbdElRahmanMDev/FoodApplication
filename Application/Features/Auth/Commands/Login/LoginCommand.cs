using Application.Authentication;
using Application.Common.Errors;
using Application.Common.Results;
using Application.DTOs.User;
using Domain.IRepository;
using FluentValidation;
using MediatR;

namespace Application.Features.Auth.Commands.Login
{
    public record LoginCommand(string email, string password) : IRequest<RequestResult<UserLoginDto>>;

    public class LoginCommandHandler : IRequestHandler<LoginCommand, RequestResult<UserLoginDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtProvider _jwtProvider;
        private readonly IValidator<LoginCommand> _validator;

        public LoginCommandHandler(IUserRepository userRepository, IJwtProvider jwtProvider, IValidator<LoginCommand> validator)
        {
            _validator = validator;
            _userRepository = userRepository;
            _jwtProvider = jwtProvider;
        }
        public async Task<RequestResult<UserLoginDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var validateResult = _validator.Validate(request);
            if (!validateResult.IsValid)
            {
                var errorMessage = string.Join(", ", validateResult.Errors.Select(e => e.ErrorMessage));
                return RequestResult<UserLoginDto>.Failure(UserError.InvalidInput, errorMessage);
            }
            var user = _userRepository
                 .Get(x => x.Email == request.email && x.Status == Domain.Entities.Common.UserStatus.Approved)
                 .Select(x => new UserDataDto(x.Id, x.Username, x.Email, x.Role.Name, x.Status.ToString(), x.Password))
                 .SingleOrDefault();

            if (user is null)
                return RequestResult<UserLoginDto>.Failure(UserError.UserNotFound, "User Not Found");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.password, user.Password);
            if (!isPasswordValid)
                return RequestResult<UserLoginDto>.Failure(UserError.InvalidCredentials, "Invalid credentials");

            var (token, expire) = _jwtProvider.GenerateToken(user);

            var userLoginDto = new UserLoginDto(email: user.Email, Token: token, RoleName: user.RoleName, ExpireIn: expire, UserName: user.Username);

            return RequestResult<UserLoginDto>.Success(userLoginDto);

        }
    }
}
