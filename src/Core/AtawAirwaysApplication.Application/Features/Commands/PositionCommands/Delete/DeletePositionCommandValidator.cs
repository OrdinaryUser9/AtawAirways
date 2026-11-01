using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.PositionCommands.Delete;

public class DeletePositionCommandValidator : AbstractValidator<DeletePositionCommandRequest>
{
    public DeletePositionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Position ID is required.");
    }
}
