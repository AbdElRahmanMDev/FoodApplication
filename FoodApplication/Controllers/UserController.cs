using Application.CQRS.User.Commands.Login;
using Application.CQRS.User.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Http;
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
            _mediator=mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody]CreateUserCommand request)
        {
         var result=  await _mediator.Send(request);
            return Ok(result);  
        }
        //[HttpPost("Login")]
        //public async Task<IActionResult> Login([FromBody] LoginCommand request)
        //{
        //    var result = await _mediator.Send(request);
        //    return Ok(result._value);
        //}
    }
}
