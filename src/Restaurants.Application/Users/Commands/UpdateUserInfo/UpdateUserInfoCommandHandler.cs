using MediatR;

using Microsoft.AspNetCore.Identity;

using Restaurants.Application.Users.Services;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.RepositoryContracts;

namespace Restaurants.Application.Users.Commands.UpdateUserInfo;

public class UpdateUserInfoCommandHandler : IRequestHandler<UpdateUserInfoCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserService _userService;
    private readonly IUserStore<User> _userStore;

    public UpdateUserInfoCommandHandler(IUnitOfWork unitOfWork, IUserService userService, IUserStore<User> userStore)
    {
        _unitOfWork = unitOfWork;
        _userService = userService;
        _userStore = userStore;
    }
    public async Task Handle(UpdateUserInfoCommand request, CancellationToken cancellationToken)
    {
        var user = _userService.GetCurrentUser();
        if (user == null)
        {
            throw new UnAuthenticatedException("User is not authenticated");
        }
        var userDB = await _userStore.FindByIdAsync(user.Id.ToString(), cancellationToken).ConfigureAwait(false);
        if (userDB == null)
        {
            throw new UnAuthenticatedException($"User is not authenticated");
        }
        userDB.DateOfBirth = request.DateOfBirth;
        userDB.Nationality = request.Nationality;
        await _userStore.UpdateAsync(userDB, cancellationToken).ConfigureAwait(false);
    }
}
