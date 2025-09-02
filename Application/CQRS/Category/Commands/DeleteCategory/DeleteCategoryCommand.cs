using Application.Common.Results;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.CQRS.Category.Commands.DeleteCategory
{
    public record DeleteRecipeCommand(int id):IRequest<RequestResult<bool>>;

    public class DeleteCategoryHandler : IRequestHandler<DeleteRecipeCommand, RequestResult<bool>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<RequestResult<bool>> Handle(DeleteRecipeCommand request, CancellationToken cancellationToken)
        {
            var IsExist = await _categoryRepository.IsExist(x => x.Id == request.id);
            if(!IsExist)
                return RequestResult<bool>.Failure(Common.Enums.ErrorCode.NotFound,"Category is Not Found");

            var category = await _categoryRepository.GetByIdAsync(request.id);
            await _categoryRepository.SoftDelete(category!);

            return RequestResult<bool>.Success(true, "Successfuly Deleted");

        }
    }
}
