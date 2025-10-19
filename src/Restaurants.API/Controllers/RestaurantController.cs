using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Dtos.Restaurants;
using Restaurants.Application.ServiceContracts;

namespace Restaurants.API.Controllers
{
    [Route("api/restaurants")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurantService _restaurantService;
        private readonly IValidator<CreateRestaurantDto> _validator;

        public RestaurantController(IRestaurantService restaurantService, IValidator<CreateRestaurantDto> validator)
        {
            this._restaurantService = restaurantService;
            this._validator = validator;
        }
        [HttpGet]
        public async Task<ActionResult<List<RestaurantDto>>> Get()
        {
            return await _restaurantService.GetAllRestaurantsAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RestaurantDto>> Get(int id)
        {
            var restaurant = await _restaurantService.GetRestaurantByIdAsync(id);
            if (restaurant == null)
                return NotFound();
            return restaurant;
        }

        [HttpPost]
        public async Task<ActionResult<RestaurantDto>> Create(CreateRestaurantDto createRestaurantDto)
        {
            _validator.ValidateAndThrow(createRestaurantDto);

            return await _restaurantService.CreateRestaurantAsync(createRestaurantDto);
        }
    }
}
