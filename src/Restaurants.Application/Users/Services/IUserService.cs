using Restaurants.Application.Users.Dto;

namespace Restaurants.Application.Users.Services;

public interface IUserService
{
    CurrentUser? GetCurrentUser();
}
