using Application.CQRS.Category.Commands;
using Application.CQRS.Category.Commands.DeleteCategory;
using Application.CQRS.Category.Queries;
using FoodApplication.Common.Responses;
using FoodApplication.ViewModels.Category;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodApplication.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]

        public async Task<EndpointResponse<CategoryResponseViewModel>> GetCategoryById(Guid id)
        {
            var result = await _mediator.Send(new GetCategoryById(id));
            if (!result.IsSuccess)
                return EndpointResponse<CategoryResponseViewModel>.Failure(result.message, result.ErrorCode);

            return EndpointResponse<CategoryResponseViewModel>.Success(new CategoryResponseViewModel(result.Data.Name), result.message);
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<EndpointResponse<IEnumerable<CategoryResponseViewModel>>> GetAllCategoriesAsync()
        {
            var query = new GetAllCategories();
            var result = await _mediator.Send(query);

            if (!result.IsSuccess)
                return EndpointResponse<IEnumerable<CategoryResponseViewModel>>.Failure(result.message, result.ErrorCode);

            var categories = result.Data.Select(categoryDto => new CategoryResponseViewModel(categoryDto.Name));

            return EndpointResponse<IEnumerable<CategoryResponseViewModel>>.Success(categories);
        }

        [HttpPost]
        public async Task<EndpointResponse<CreateCategoryResponseViewModel>> CreateCategory([FromBody] CreateCategoryRequestViewModel request)
        {
            var result = await _mediator.Send(new CreateCategoryCommand(request.Name));

            if (!result.IsSuccess)
                return EndpointResponse<CreateCategoryResponseViewModel>.Failure(result.message, result.ErrorCode);

            return EndpointResponse<CreateCategoryResponseViewModel>.Success(new CreateCategoryResponseViewModel(result.Data.Name), result.message);
        }

        [HttpDelete("{id}")]
        public async Task<EndpointResponse<bool>> DeleteCategory(Guid id)
        {
            var result = await _mediator.Send(new DeleteRecipeCommand(id));
            if (!result.IsSuccess)
                return EndpointResponse<bool>.Failure(result.message, result.ErrorCode);

            return EndpointResponse<bool>.Success(true, result.message);
        }
    }
}
