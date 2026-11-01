using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.CheckIn;

public class CheckInBookingCommandValidator : AbstractValidator<CheckInBookingCommandRequest>
{
    public CheckInBookingCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Booking ID is required.");
    }
}
