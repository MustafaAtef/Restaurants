using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.DeleteRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Application.Restaurants.Queries.GetAllRestaurants;
using Restaurants.Application.Restaurants.Queries.GetRestaurantById;

namespace Restaurants.API.Controllers
{
    [Route("api/restaurants")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IValidator<CreateRestaurantCommand> _validator;

        public RestaurantController(IMediator mediator, IValidator<CreateRestaurantCommand> validator)
        {
            this._mediator = mediator;
            this._validator = validator;
        }
        [HttpGet]
        public async Task<ActionResult<List<RestaurantDto>>> Get()
        {
            return await _mediator.Send(new GetAllRestaurantsQuery());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RestaurantDto>> Get(int id)
        {
            return await _mediator.Send(new GetRestaurantByIdQuery { Id = id });
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateRestaurantCommand createRestaurantCommand)
        {
            _validator.ValidateAndThrow(createRestaurantCommand);
            var restaurantId = await _mediator.Send(createRestaurantCommand);
            return CreatedAtAction(nameof(Get), new { id = restaurantId }, null);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteRestaurantCommand { Id = id });
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult> Update(int id, UpdateRestaurantCommand updateRestaurantCommand)
        {
            updateRestaurantCommand.Id = id;
            await _mediator.Send(updateRestaurantCommand);
            return NoContent();
        }
    }
}
