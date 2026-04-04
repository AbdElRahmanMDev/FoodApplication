using Application.Authentication;
using Application.Common.Errors;
using Application.Common.Results;
using Application.DTOs.User;
using Domain.IRepository;
using FluentValidation;
using MediatR;

namespace Application.Features.Auth.Commands.Login
{
    public record LoginCommand(string email, string password) : IRequest<Result<UserLoginDto>>;

    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<UserLoginDto>>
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
        public async Task<Result<UserLoginDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var validateResult = _validator.Validate(request);
            if (!validateResult.IsValid)
            {
                var errorMessage = string.Join(", ", validateResult.Errors.Select(e => e.ErrorMessage));
                return Result.Failure<UserLoginDto>(UserError.InvalidInput, errorMessage);
            }
            var user = _userRepository
                 .Get(x => x.Email == request.email && x.Status == Domain.Entities.Common.UserStatus.Approved)
                 .Select(x => new UserDataDto(x.Id, x.Username, x.Email, x.Role.Name, x.Status.ToString(), x.Password))
                 .SingleOrDefault();

            if (user is null)
                return Result.Failure<UserLoginDto>(UserError.UserNotFound, "User Not Found");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.password, user.Password);
            if (!isPasswordValid)
                return Result.Failure<UserLoginDto>(UserError.InvalidCredentials, "Invalid credentials");

            var (token, expire) = _jwtProvider.GenerateToken(user);

            var userLoginDto = new UserLoginDto(email: user.Email, Token: token, RoleName: user.RoleName, ExpireIn: expire, UserName: user.Username);

            return Result<UserLoginDto>.Success(userLoginDto);

        }
    }
}
