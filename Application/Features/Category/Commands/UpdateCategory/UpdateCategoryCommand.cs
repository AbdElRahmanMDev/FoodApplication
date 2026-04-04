using Application.Common.Errors;
using Application.Common.Results;
using Application.DTOs.Category;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repositories.GenericRepository;

namespace Application.Features.Category.Commands.UpdateCategory
{
    public record UpdateCategoryCommand(Guid Id, string Name, string Description) : IRequest<Result<CategoryResponseDTO>>;

    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, Result<CategoryResponseDTO>>
    {
        private readonly IGenericRepository<Domain.Entities.Category> _categoryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateCategoryHandler> _logger;
        private readonly IValidator<UpdateCategoryCommand> _validator;

        public UpdateCategoryHandler(
            IGenericRepository<Domain.Entities.Category> categoryRepository,
            IMapper mapper,
            ILogger<UpdateCategoryHandler> logger,
            IValidator<UpdateCategoryCommand> validator)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _logger = logger;
            _validator = validator;
        }

        public async Task<Result<CategoryResponseDTO>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            // Validate the command
            var validateResult = _validator.Validate(request);
            if (!validateResult.IsValid)
            {
                var errorMessage = string.Join(", ", validateResult.Errors.Select(e => e.ErrorMessage));
                return Result.Failure<CategoryResponseDTO>(CategoryError.InValidInput, errorMessage);
            }

            // Check if category exists
            var existingCategory = await _categoryRepository.GetByIdAsync(request.Id);
            if (existingCategory == null)
            {
                return Result.Failure<CategoryResponseDTO>(CategoryError.CategoryNotFound, "Category not found");
            }

            // Check if another category with the same name already exists (excluding current category)
            var categoryWithSameName = await _categoryRepository.IsExist(x => x.Name == request.Name && x.Id != request.Id);
            if (categoryWithSameName)
            {
                return Result.Failure<CategoryResponseDTO>(CategoryError.CategoryAlreadyExist, "Category with this name already exists");
            }

            // Update category properties
            existingCategory.Name = request.Name;
            existingCategory.Description = request.Description;

            // Update and save changes
            _categoryRepository.UpdateAsync(existingCategory);
            await _categoryRepository.SaveChangesAsync();

            // Map to DTO and return success
            var result = _mapper.Map<CategoryResponseDTO>(existingCategory);
            _logger.LogInformation("Updated category: {@Category}", result);

            return Result<CategoryResponseDTO>.Success(result, "Category updated successfully");
        }
    }
}


