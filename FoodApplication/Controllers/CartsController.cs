using Application.Features.ORDER_MANAGEMENT.Commands.AddToCart;
using FoodApplication.ViewModels.Cart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CartsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("add")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartViewModel request)
        {
            var result = await _mediator.Send(new AddToCartCommand(request.MenuItemId, request.Quantity));

            if (result.IsSuccess)
                return Ok(result.Value);
            var statusCode = result.Error.StatusCode ?? StatusCodes.Status400BadRequest;
            return StatusCode(statusCode, result.Error);
        }
    }
}

