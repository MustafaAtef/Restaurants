using AutoMapper;
using Restaurants.Application.Dtos;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Dtos.Dishes;

public class DishProfile : Profile
{
    public DishProfile()
    {
        CreateMap<Dish, DishDto>().ReverseMap();
    }
}
