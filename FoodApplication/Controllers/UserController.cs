//using Application.CQRS.User.Queries.GetAdminNotifications;
//using Application.Features.Auth.Commands.AssignRole;
//using Application.Features.Auth.Commands.DeactivateUser;
//using Application.Features.Auth.Commands.Login;
//using Application.Features.Auth.Commands.Register;
//using Application.Features.Auth.Commands.UpdateUserStatus;
//using FoodApplication.ViewModels.User;
//using MediatR;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace FoodApplication.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UserController : ControllerBase
//    {
//        private readonly IMediator _mediator;
//        public UserController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        [HttpPost("Register")]
//        public async Task<IActionResult> Register([FromBody] CreateUserCommand request)
//        {
//            var result = await _mediator.Send(request);
//            if (result.IsSuccess)
//                return Ok(result.Data);

//            var statusCode = result.ErrorCode.StatusCode ?? StatusCodes.Status400BadRequest;
//            return StatusCode(statusCode, new
//            {
//                message = result.message,
//                error = result.ErrorCode.StatusCode
//            });
//        }



//        [HttpPost("Login")]
//        public async Task<IActionResult> Login([FromBody] LoginCommand request)
//        {
//            var result = await _mediator.Send(request);
//            if (result.IsSuccess)
//                return Ok(result.Value);

//            var statusCode = result.Error.StatusCode ?? StatusCodes.Status400BadRequest;
//            return StatusCode(statusCode, result.Error);

//        }

//        [HttpGet("Notifications/{userId}")]
//        public async Task<IActionResult> GetNotifications([FromRoute] Guid userId)
//        {
//            var result = await _mediator.Send(new GetAdminNotificationsQuery(userId));
//            if (result.IsSuccess)
//                return Ok(result.Value);
//            var statusCode = result.Error.StatusCode ?? StatusCodes.Status400BadRequest;
//            return StatusCode(statusCode, result.Error);

//        }

//        [HttpPatch("UpdateUserStatus")]

//        public async Task<IActionResult> UpdateUserStatus([FromBody] UpdateUserStatusCommand request)
//        {
//            var result = await _mediator.Send(request);
//            if (result.IsSuccess)
//                return Ok(result.Value);

//            var statusCode = result.Error.StatusCode ?? StatusCodes.Status400BadRequest;
//            return StatusCode(statusCode, result.Error);
//        }

//        [HttpPatch("DeactivateUser/{userId}")]
//        public async Task<IActionResult> DeactivateUser([FromRoute] Guid userId)
//        {
//            var result = await _mediator.Send(new DeactivateCommand(userId));
//            if (result.IsSuccess)
//                return Ok(result.Value);
//            var statusCode = result.Error.StatusCode ?? StatusCodes.Status400BadRequest;
//            return StatusCode(statusCode, result.Error);
//        }

//        [HttpPatch("AssignRole")]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto assignRoleDto)
//        {
//            var result = await _mediator.Send(new AssignRoleCommand(assignRoleDto.userId, assignRoleDto.roleId));
//            if (result.IsSuccess)
//                return Ok(result.Value);
//            var statusCode = result.Error.StatusCode ?? StatusCodes.Status400BadRequest;
//            return StatusCode(statusCode, result.Error);
//        }
//    }
//}
