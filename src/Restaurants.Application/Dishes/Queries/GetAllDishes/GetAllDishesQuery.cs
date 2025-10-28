using MediatR;

using Restaurants.Application.Dishes.Dtos;

namespace Restaurants.Application.Dishes.Queries.GetAllDishes;

public class GetAllDishesQuery : IRequest<List<DishDto>>
{
    public int RestaurantId
    {
        get; init;
    }
}
