using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Users.Commands.AssignUserRole;
using Restaurants.Application.Users.Commands.UpdateUserInfo;
using Restaurants.Domain.Constants;

namespace Restaurants.API.Controllers
{
    [Route("api/identity")]
    [ApiController]
    [Authorize]
    public class IdentityController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IValidator<AssignUserRoleCommand> validator;

        public IdentityController(IMediator mediator, IValidator<AssignUserRoleCommand> validator)
        {
            _mediator = mediator;
            this.validator = validator;
        }
        [HttpPatch("user")]
        public async Task<IActionResult> UpdateUserProfile(UpdateUserInfoCommand request)
        {
            await _mediator.Send(request).ConfigureAwait(false);
            return NoContent();
        }

        [HttpPost("user/role")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> AssignUserRole(AssignUserRoleCommand request)
        {
            validator.ValidateAndThrow(request);
            await _mediator.Send(request).ConfigureAwait(false);
            return NoContent();
        }
    }
}
