using Application.Common.Results;
using Application.DTOs.User;
using Domain.IRepository;
using MediatR;
using Domain.Entities;
using AutoMapper;
namespace Application.CQRS.User.Commands.Register
{
    public record CreateUserCommand(string email,string Username,string Password,string country,string phoneNumber,string ConfirmPassword) : IRequest<RequestResult<UserDto>>;

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, RequestResult<UserDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public CreateUserCommandHandler(IUserRepository userRepository,IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<RequestResult<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var isExist = await _userRepository.IsExist(x => x.Email == request.email);
            if (isExist)
                return RequestResult<UserDto>.Failure(Common.Enums.ErrorCode.EmailIsAlreadyExist, "Email is already in use.");

            // ✅ Hash the password before saving
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new Domain.Entities.User()
            {
                Email = request.email,
                Password = hashedPassword, // ✅ Store hashed password
                Country = request.country,
                PhoneNumber = request.phoneNumber,
                Username = request.Username
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChanges();

            var userDto = _mapper.Map<UserDto>(user);
            return RequestResult<UserDto>.Success(userDto, "User created successfully");
        }
    }
}
