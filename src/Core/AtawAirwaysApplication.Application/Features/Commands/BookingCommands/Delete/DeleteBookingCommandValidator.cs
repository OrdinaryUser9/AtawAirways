using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.Delete;

public class DeleteBookingCommandValidator : AbstractValidator<DeleteBookingCommandRequest>
{
    public DeleteBookingCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Booking ID is required.");
    }
}
