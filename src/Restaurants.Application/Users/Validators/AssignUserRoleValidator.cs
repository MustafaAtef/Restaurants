using FluentValidation;

using Restaurants.Application.Users.Commands.AssignUserRole;

namespace Restaurants.Application.Users.Validators;

public class AssignUserRoleValidator : AbstractValidator<AssignUserRoleCommand>
{
    public AssignUserRoleValidator()
    {
        RuleFor(ur => ur.Email)
        .NotEmpty().WithMessage("Email is required")
        .EmailAddress().WithMessage("Email is not valid");

        RuleFor(ur => ur.Role).NotEmpty().WithMessage("Role is required");
    }
}
