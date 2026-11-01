using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.PositionCommands.Update;

public class UpdatePositionCommandValidator : AbstractValidator<UpdatePositionCommandRequest>
{
    public UpdatePositionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Position ID is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Position name is required.")
            .MaximumLength(100).WithMessage("Position name cannot exceed 100 characters.");
    }
}
