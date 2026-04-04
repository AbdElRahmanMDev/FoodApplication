using FluentValidation;

namespace Application.Features.Auth.Commands.Login
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {

            RuleFor(x => x.email)
                           .NotEmpty().WithMessage("Email is required.")
                           .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
