using FluentValidation;

namespace Application.Features.Category.Commands.UpdateCategory
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage("Category ID is required");

            RuleFor(command => command.Name)
                .NotEmpty()
                .WithMessage("Category name is required")
                .MaximumLength(50)
                .WithMessage("Category name cannot exceed 50 characters");

            RuleFor(command => command.Description)
                .NotEmpty()
                .WithMessage("Category description is required");
        }
    }
}
