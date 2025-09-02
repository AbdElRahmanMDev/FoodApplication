using Application.Authentication;
using Application.Common.Results;
using Application.DTOs.User;
using Domain.IRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.CQRS.User.Commands.Login
{
    public record LoginCommand(string email,string password) : IRequest<RequestResult<UserLoginDto>>;

    public class LoginCommandHandler : IRequestHandler<LoginCommand, RequestResult<UserLoginDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtProvider _jwtProvider;
        public LoginCommandHandler(IUserRepository userRepository,IJwtProvider jwtProvider)
        {
            _userRepository = userRepository;
            _jwtProvider = jwtProvider;
        }
        public async Task<RequestResult<UserLoginDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user =await  _userRepository.GetWithFilter(x => x.Email == request.email);
            if (user is null)
                return RequestResult<UserLoginDto>.Failure(Common.Enums.ErrorCode.UserNotFound, "User Not Found");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.password, user.Password);
            if (!isPasswordValid)
                return RequestResult<UserLoginDto>.Failure(Common.Enums.ErrorCode.InValidPassword, "Invalid credentials");

            var (token, expire) = _jwtProvider.GenerateToken(user);

            var userLoginDto = new UserLoginDto(email: user.Email, Token: token, ExpireIn: expire, UserName: user.Username);

            return RequestResult<UserLoginDto>.Success(userLoginDto);

        }
    }
}
