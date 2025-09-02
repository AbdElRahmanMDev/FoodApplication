using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.CQRS.User.Commands.Login
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator() {

            RuleFor(x => x.email)
                           .NotEmpty().WithMessage("Email is required.")
                           .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
