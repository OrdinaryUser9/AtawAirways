using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.ChangeSeat;

public class ChangeBookingSeatCommandValidator : AbstractValidator<ChangeBookingSeatCommandRequest>
{
    public ChangeBookingSeatCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Booking ID is required.");

        RuleFor(x => x.NewSeat)
            .NotEmpty().WithMessage("New seat is required.")
            .MaximumLength(3).WithMessage("Seat code cannot exceed 3 characters.");
    }
}
