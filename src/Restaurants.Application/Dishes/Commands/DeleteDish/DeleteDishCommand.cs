using MediatR;

namespace Restaurants.Application.Dishes.Commands.DeleteDish;

public class DeleteDishCommand : IRequest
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
