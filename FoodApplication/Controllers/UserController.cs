using Application.CQRS.User.Queries.GetAdminNotifications;
using Application.Features.Auth.Commands.Login;
using Application.Features.Auth.Commands.Register;
using Application.Features.Auth.Commands.UpdateUserStatus;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FoodApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] CreateUserCommand request)
        {
            var result = await _mediator.Send(request);
            if (result.IsSuccess)
                return Ok(result.Data);

            var statusCode = result.ErrorCode.StatusCode ?? StatusCodes.Status400BadRequest;
            return StatusCode(statusCode, result.ErrorCode);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand request)
        {
            var result = await _mediator.Send(request);
            if (result.IsSuccess)
                return Ok(result.Data);

            var statusCode = result.ErrorCode.StatusCode ?? StatusCodes.Status400BadRequest;
            return StatusCode(statusCode, result.ErrorCode);

        }

        [HttpGet("Notifications/{userId}")]
        public async Task<IActionResult> GetNotifications([FromRoute] Guid userId)
        {
            var result = await _mediator.Send(new GetAdminNotificationsQuery(userId));
            if (result.IsSuccess)
                return Ok(result.Data);
            var statusCode = result.ErrorCode.StatusCode ?? StatusCodes.Status400BadRequest;
            return StatusCode(statusCode, result.ErrorCode);

        }

        [HttpPost("UpdateUserStatus")]

        public async Task<IActionResult> UpdateUserStatus([FromBody] UpdateUserStatusCommand request)
        {
            var result = await _mediator.Send(request);
            if (result.IsSuccess)
                return Ok(result.message);

            var statusCode = result.ErrorCode.StatusCode ?? StatusCodes.Status400BadRequest;
            return StatusCode(statusCode, result.ErrorCode);
        }


    }
}
