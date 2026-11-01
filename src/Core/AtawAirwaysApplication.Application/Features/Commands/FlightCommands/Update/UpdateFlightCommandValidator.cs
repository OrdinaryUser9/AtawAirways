using AtawAirwaysApplication.Application.Features.Commands.FlightCommands.Create;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.Update;

public class UpdateFlightCommandValidator : AbstractValidator<UpdateFlightCommandRequest>
{
    public UpdateFlightCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Flight ID is required.");

        RuleFor(x => x.FlightTime)
            .GreaterThan(DateTime.UtcNow).WithMessage("Flight time must be in the future.");

        RuleFor(x => x.FlightDuration)
            .GreaterThan(TimeSpan.Zero).WithMessage("Flight duration must be greater than zero.");

        RuleFor(x => x.AircraftId)
            .NotEmpty().WithMessage("Aircraft ID is required.");

        RuleFor(x => x.FromAirportId)
            .NotEmpty().WithMessage("Departure airport ID is required.");

        RuleFor(x => x.ToAirportId)
            .NotEmpty().WithMessage("Arrival airport ID is required.")
            .NotEqual(x => x.FromAirportId).WithMessage("Departure and arrival airports cannot be the same.");
    }
}
