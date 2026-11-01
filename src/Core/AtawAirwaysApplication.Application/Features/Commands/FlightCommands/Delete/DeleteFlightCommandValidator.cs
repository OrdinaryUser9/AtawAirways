using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.Delete;

public class DeleteFlightCommandValidator : AbstractValidator<DeleteFlightCommandRequest>
{
    public DeleteFlightCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Flight ID is required.");
    }
}
