using Application.Common.Errors;
using Application.Common.Results;
using Application.DTOs.Category;
using AutoMapper;
using Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repositories.GenericRepository;
namespace Application.CQRS.Category.Commands
{
    public record CreateCategoryCommand(string Name) : IRequest<RequestResult<CategoryResponseDTO>>;


    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, RequestResult<CategoryResponseDTO>>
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
        public async Task<RequestResult<CategoryResponseDTO>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var validateResult = _validator.Validate(request);
            if (!validateResult.IsValid)
            {
                var errorMessage = string.Join(", ", validateResult.Errors.Select(e => e.ErrorMessage));
                return RequestResult<CategoryResponseDTO>.Failure(CategoryError.InValidInput, errorMessage);
            }
            var CategoryExist = await _categoryRepository.IsExist(x => x.Name == request.Name);
            if (CategoryExist)
                return RequestResult<CategoryResponseDTO>.Failure(CategoryError.CategoryAlreadyExist, "Category is Already Exist");

            var category = _mapper.Map<Domain.Entities.Category>(request);

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();
            var result = _mapper.Map<CategoryResponseDTO>(category);
            _logger.LogInformation("Created new category: {@Category}", result);

            return RequestResult<CategoryResponseDTO>.Success(result, "Category is Created Successfully");

        }
    }
}
