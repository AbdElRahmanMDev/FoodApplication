using Application.Common.Errors;
using Application.Common.Results;
using Application.Common.User;
using Application.DTOs.User;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.Common;
using Domain.IRepository;
using FluentValidation;
using FoodApplication.Common.Interfaces;
using Mapster;
using MediatR;
using Restaurants.Domain.Repositories.GenericRepository;

namespace Application.Features.Auth.Commands.Register
{
    public record CreateUserCommand(string Email, string Username, string Password, string Country, string PhoneNumber, string ConfirmPassword, Guid RoleId) : IRequest<Result<UserDto>>;

    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required.")
                .MinimumLength(3).WithMessage("Username must be at least 3 characters.")
                .MaximumLength(20).WithMessage("Username must not exceed 20 characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
                .Matches(@"\d").WithMessage("Password must contain at least one digit.")
                .Matches(@"[\W_]").WithMessage("Password must contain at least one special character.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required.")
                .Equal(x => x.Password).WithMessage("Passwords do not match.");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Phone number must be valid and include country code (10–15 digits).");


        }
    }


    public class CreateUserCommandHandler : BaseRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<Role> _roleRepository;
        private readonly IGenericRepository<Notification> _notificationRepository;

        private readonly IMapper _mapper;
        private readonly IValidator<CreateUserCommand> _validator;

        private readonly IBackgroundJobService _backgroundJobService;

        private readonly INotificationService _notificationService;

        public CreateUserCommandHandler(IUserRepository userRepository,
            IMapper mapper, IGenericRepository<Role> roleRepository,
            IValidator<CreateUserCommand> validator,
            IBackgroundJobService backgroundJobService,
            IGenericRepository<Notification> notificationRepository,
            UserState userState,
            INotificationService notificationService) : base(validator, userState)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _roleRepository = roleRepository;
            _backgroundJobService = backgroundJobService;
            _notificationRepository = notificationRepository;
            _notificationService = notificationService;
        }



        protected override async Task<Result<UserDto>> HandleValidatedAsync(
                CreateUserCommand request, CancellationToken cancellationToken)
        {

            var role = await _roleRepository.IsExist(x => x.Id == request.RoleId);
            if (!role)
                return Result.Failure<UserDto>(RoleError.RoleNotFound, "Role not found.");

            var isExist = await _userRepository.IsExist(x => x.Email == request.Email);
            if (isExist)
                return Result.Failure<UserDto>(UserError.DuplicatedEmail, "Email is already in use.");

            // ✅ Hash the password before saving
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = request.Adapt<User>();
            user.Password = hashedPassword;


            if (user.RoleId == Guid.Parse("33333333-3333-3333-3333-333333333333"))
                user.Status = UserStatus.Approved;


            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            var adminUserId = _userRepository
               .Get(x => x.Role.Name == "Admin")
               .Select(x => x.Id)
               .SingleOrDefault();

            if (user.RoleId != Guid.Parse("33333333-3333-3333-3333-333333333333"))
                await _notificationService.SendNotificationAsync(
                    adminUserId,
                    "New User Registered",
                    $"A new user has joined: {user.Username}",
                    NotificationType.Promotion
                );

            var userDto = _mapper.Map<UserDto>(user);
            userDto.Status = user.Status.ToString();
            return Result<UserDto>.Success(userDto, "User created successfully");
        }

        public async Task NotifiyAdmin(Guid newUserId, string username)
        {
            var adminUsers = _userRepository
                .Get(x => x.Role.Name == "Admin")
                .Select(x => x.Id)
                .ToList();

            if (adminUsers.Any())
            {
                foreach (var adminUserId in adminUsers)
                {
                    var notification = new Notification
                    {
                        UserId = adminUserId, // you’ll implement this method
                        Message = $"New user '{username}' registered and is waiting for approval.",
                        Type = NotificationType.System
                    };

                    await _notificationRepository.AddAsync(notification);
                    await _notificationRepository.SaveChangesAsync();
                }
            }


        }


    }
}
