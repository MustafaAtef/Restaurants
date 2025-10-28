using MediatR;

namespace Restaurants.Application.Users.Commands.AssignUserRole;

public class AssignUserRoleCommand : IRequest
{
    public string Email
    {
        get; set;
    }
    public string Role
    {
        get; set;
    }
}
