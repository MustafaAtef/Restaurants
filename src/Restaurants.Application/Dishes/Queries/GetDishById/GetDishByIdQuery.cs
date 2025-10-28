using MediatR;

using Restaurants.Application.Dishes.Dtos;

namespace Restaurants.Application.Dishes.Queries.GetDishById;

public class GetDishByIdQuery : IRequest<DishDto>
{
    public int RestaurantId
    {
        get; init;
    }
    public int DishId
    {
        get; init;
    }
}
