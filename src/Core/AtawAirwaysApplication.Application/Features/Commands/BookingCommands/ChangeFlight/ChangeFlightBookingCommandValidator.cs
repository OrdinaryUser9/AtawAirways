using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.ChangeFlight;

public class ChangeBookingFlightCommandValidator : AbstractValidator<ChangeBookingFlightCommandRequest>
{
    public ChangeBookingFlightCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Booking ID is required.");

        RuleFor(x => x.NewFlightId)
            .NotEmpty().WithMessage("New flight ID is required.");
    }
}
