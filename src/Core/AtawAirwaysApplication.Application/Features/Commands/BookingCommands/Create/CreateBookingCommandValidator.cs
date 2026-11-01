using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.Create;

public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommandRequest>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.Seat)
            .NotEmpty().WithMessage("Seat is required.")
            .MaximumLength(3).WithMessage("Seat code cannot exceed 3 characters.");

        RuleFor(x => x.TravelClass)
            .IsInEnum().WithMessage("Invalid travel class.");

        RuleFor(x => x.PassengerId)
            .NotEmpty().WithMessage("Passenger ID is required.");

        RuleFor(x => x.FlightId)
            .NotEmpty().WithMessage("Flight ID is required.");
    }
}
