using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.RemoveCrew;

public class RemoveCrewFromFlightCommandValidator : AbstractValidator<RemoveCrewFromFlightCommandRequest>
{
    public RemoveCrewFromFlightCommandValidator()
    {
        RuleFor(x => x.FlightId)
            .NotEmpty().WithMessage("Flight ID is required.");

        RuleFor(x => x.WorkerId)
            .NotEmpty().WithMessage("Worker ID is required.");
    }
}
