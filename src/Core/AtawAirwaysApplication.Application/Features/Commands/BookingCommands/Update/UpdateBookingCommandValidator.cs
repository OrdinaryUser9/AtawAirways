using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.Update;

public class UpdateBookingCommandValidator : AbstractValidator<UpdateBookingCommandRequest>
{
    public UpdateBookingCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Booking ID is required.");

        RuleFor(x => x.Seat)
            .NotEmpty().WithMessage("Seat is required.")
            .MaximumLength(3).WithMessage("Seat code cannot exceed characters.");

        RuleFor(x => x.TravelClass)
            .IsInEnum().WithMessage("Invalid travel class.");

        RuleFor(x => x.PassengerId)
            .NotEmpty().WithMessage("Passenger ID is required.");

        RuleFor(x => x.FlightId)
            .NotEmpty().WithMessage("Flight ID is required.");
    }
}
