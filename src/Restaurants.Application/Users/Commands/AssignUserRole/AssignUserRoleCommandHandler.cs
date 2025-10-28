using MediatR;

using Microsoft.AspNetCore.Identity;

using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;

namespace Restaurants.Application.Users.Commands.AssignUserRole;

public class AssignUserRoleCommandHandler : IRequestHandler<AssignUserRoleCommand>
{
    private readonly UserManager<User> userManager;
    private readonly RoleManager<IdentityRole> roleManager;

    public AssignUserRoleCommandHandler(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        this.userManager = userManager;
        this.roleManager = roleManager;
    }
    public async Task Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email).ConfigureAwait(false);
        if (user == null)
        {
            throw new BadRequestException("User not found");
        }
        var role = await roleManager.FindByNameAsync(request.Role).ConfigureAwait(false);
        if (role == null)
        {
            throw new BadRequestException("Role not found");
        }
        await userManager.AddToRoleAsync(user, request.Role).ConfigureAwait(false);
    }
}
