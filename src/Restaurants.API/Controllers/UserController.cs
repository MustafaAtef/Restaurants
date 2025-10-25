using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Users.Commands.UpdateUserInfo;

namespace Restaurants.API.Controllers
{
    [Route("api/identity")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPatch]
        [Authorize]
        public async Task<IActionResult> UpdateUserProfile(UpdateUserInfoCommand request)
        {
            await _mediator.Send(request);
            return NoContent();
        }
    }
}
