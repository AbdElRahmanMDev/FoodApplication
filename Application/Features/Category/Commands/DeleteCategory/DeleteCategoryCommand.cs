using Application.Common.Errors;
using Application.Common.Results;
using Domain.Interfaces;
using MediatR;

namespace Application.CQRS.Category.Commands.DeleteCategory
{
    public record DeleteRecipeCommand(Guid id) : IRequest<Result<bool>>;

    public class DeleteCategoryHandler : IRequestHandler<DeleteRecipeCommand, Result<bool>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<Result<bool>> Handle(DeleteRecipeCommand request, CancellationToken cancellationToken)
        {
            var IsExist = await _categoryRepository.IsExist(x => x.Id == request.id);
            if (!IsExist)
                return Result.Failure<bool>(CategoryError.NotFound, "Category is Not Found");

            var category = await _categoryRepository.GetByIdAsync(request.id);
            await _categoryRepository.SoftDelete(category!);

            return Result.Success<bool>(true, "Successfuly Deleted");

        }
    }
}
