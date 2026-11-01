using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.PassengerCommands.Delete;

public class DeletePassengerCommandValidator : AbstractValidator<DeletePassengerCommandRequest>
{
    public DeletePassengerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Passenger ID is required.");
    }
}
