using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restaurants.Application.Dishes.Commands.DeleteDish;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Application.Dishes.Queries.GetAllDishes;
using Restaurants.Application.Dishes.Queries.GetDishById;

namespace Restaurants.API.Controllers
{
    [Route("api/restaurants/{restaurantId}/dishes")]
    [ApiController]
    public class DishController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IValidator<CreateDishCommand> _validator;

        public DishController(IMediator mediator, IValidator<CreateDishCommand> validator)
        {
            _mediator = mediator;
            _validator = validator;
        }

        [HttpPost]
        public async Task<ActionResult> Create(int restaurantId, CreateDishCommand createDishCommand)
        {
            _validator.ValidateAndThrow(createDishCommand);
            createDishCommand.RestaurantId = restaurantId;
            var dishId = await _mediator.Send(createDishCommand).ConfigureAwait(false);
            return CreatedAtAction(nameof(GetById), new
            {
                restaurantId = restaurantId,
                dishId = dishId
            }, null);
        }

        [HttpGet]
        public async Task<ActionResult<List<DishDto>>> GetAll(int restaurantId)
        {
            return await _mediator.Send(new GetAllDishesQuery { RestaurantId = restaurantId }).ConfigureAwait(false);
        }

        [HttpGet("{dishId}")]
        public async Task<ActionResult<DishDto>> GetById(int restaurantId, int dishId)
        {
            return await _mediator.Send(new GetDishByIdQuery { RestaurantId = restaurantId, DishId = dishId }).ConfigureAwait(false);
        }

        [HttpDelete("{dishId}")]
        public async Task<IActionResult> Delete(int restaurantId, int dishId)
        {
            await _mediator.Send(new DeleteDishCommand { RestaurantId = restaurantId, DishId = dishId }).ConfigureAwait(false);
            return NoContent();
        }
    }
}
