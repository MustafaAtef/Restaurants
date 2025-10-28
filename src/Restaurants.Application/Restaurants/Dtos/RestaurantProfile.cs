using AutoMapper;

using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Application.Restaurants.Commands.UpdateRestaurant;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.Dtos;

public class RestaurantProfile : Profile
{
    public RestaurantProfile()
    {
        CreateMap<UpdateRestaurantCommand, Restaurant>();

        CreateMap<Restaurant, RestaurantDto>()
        .ForMember(dst => dst.City, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.City))
        .ForMember(dst => dst.Street, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.Street))
        .ForMember(dst => dst.PostalCode, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.PostalCode));

        CreateMap<CreateRestaurantCommand, Restaurant>()
        .ForMember(dst => dst.Address, opt => opt.MapFrom(src => new Address
        {
            City = src.City,
            Street = src.Street,
            PostalCode = src.PostalCode
        }));

    }
}
