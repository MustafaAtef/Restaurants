using System;
using FluentValidation;
using Restaurants.Application.Dishes.Commands.CreateDish;

namespace Restaurants.Application.Dishes.Validators;

public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
{
    public CreateDishCommandValidator()
    {
        RuleFor(e => e.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

        RuleFor(e => e.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

        RuleFor(e => e.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.");

        RuleFor(e => e.KiloCalories)
            .GreaterThan(0)
            .WithMessage("KiloCalories must be greater than zero if provided.");
    }
}
