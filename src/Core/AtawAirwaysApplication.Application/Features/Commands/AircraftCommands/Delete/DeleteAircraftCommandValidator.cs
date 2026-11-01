using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AircraftCommands.Delete;

public class DeleteAircraftCommandValidator : AbstractValidator<DeleteAircraftCommandRequest>
{
    public DeleteAircraftCommandValidator()
    {
        RuleFor(x => x.AircraftId)
            .NotEmpty().WithMessage("ID is required.");
    }
}
