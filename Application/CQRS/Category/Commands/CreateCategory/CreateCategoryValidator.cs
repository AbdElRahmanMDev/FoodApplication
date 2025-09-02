using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.CQRS.Category.Commands
{
    public class CreateRecipeValidator : AbstractValidator<CreateCategoryCommand>
    {

        public CreateRecipeValidator()
        {
            RuleFor(dto => dto.Name)
                .NotEmpty()
                .WithMessage("Name Name")
                          .MaximumLength(7)
                          .WithMessage("Max Length Of Name is 7 Characters");
        }
    }
}
