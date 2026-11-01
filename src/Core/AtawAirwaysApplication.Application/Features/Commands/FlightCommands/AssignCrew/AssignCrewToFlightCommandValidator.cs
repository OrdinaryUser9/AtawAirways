using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.AssignCrew;

public class AssignCrewToFlightCommandValidator : AbstractValidator<AssignCrewToFlightCommandRequest>
{
    public AssignCrewToFlightCommandValidator()
    {
        RuleFor(x => x.FlightId)
            .NotEmpty().WithMessage("Flight ID is required.");

        RuleFor(x => x.WorkerId)
            .NotEmpty().WithMessage("Worker ID is required.");

        RuleFor(x => x.CrewPosition)
            .IsInEnum().WithMessage("Invalid crew position.");
    }
}
