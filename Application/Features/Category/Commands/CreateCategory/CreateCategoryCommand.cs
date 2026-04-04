using Application.Common.Errors;
using Application.Common.Results;
using Application.DTOs.Category;
using Application.Messaging;
using AutoMapper;
using Domain.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repositories.GenericRepository;
namespace Application.CQRS.Category.Commands
{
    public record CreateCategoryCommand(string Name, string Description) : ICommand<CategoryResponseDTO>;


    public class CreateCategoryHandler : ICommandHandler<CreateCategoryCommand, CategoryResponseDTO>
    {
        private readonly IGenericRepository<Domain.Entities.Category> _categoryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateCategoryHandler> _logger;
        private readonly IValidator<CreateCategoryCommand> _validator;

        public CreateCategoryHandler(ICategoryRepository categoryRepository, IMapper mapper, ILogger<CreateCategoryHandler> logger, IValidator<CreateCategoryCommand> validator)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _logger = logger;
            _validator = validator;
        }
        public async Task<Result<CategoryResponseDTO>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var validateResult = _validator.Validate(request);
            if (!validateResult.IsValid)
            {
                var errorMessage = string.Join(", ", validateResult.Errors.Select(e => e.ErrorMessage));
                return Result.Failure<CategoryResponseDTO>(CategoryError.InValidInput, errorMessage);
            }
            var CategoryExist = await _categoryRepository.IsExist(x => x.Name == request.Name);
            if (CategoryExist)
                return Result.Failure<CategoryResponseDTO>(CategoryError.CategoryAlreadyExist, "Category is Already Exist");

            var category = _mapper.Map<Domain.Entities.Category>(request);

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();
            var result = _mapper.Map<CategoryResponseDTO>(category);
            _logger.LogInformation("Created new category: {@Category}", result);

            return Result<CategoryResponseDTO>.Success(result);

        }
    }
}
