using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AircraftCommands.Update;

public class UpdateAircraftCommandValidator : AbstractValidator<UpdateAircraftCommandRequest>
{
    public UpdateAircraftCommandValidator()
    {
        RuleFor(x => x.AircraftId)
            .NotEmpty().WithMessage("ID is required.");
        
        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model is required");
        
        RuleFor(x => x.Manufacturer)
            .NotEmpty().WithMessage("Manufacturer is required");
        
        RuleFor(x => x.ManufactureYear)
            .NotEmpty().WithMessage("Manufacture year is required")
            .LessThanOrEqualTo((int)(DateTime.Now.Year)).WithMessage("No future models")
            .GreaterThanOrEqualTo(1919).WithMessage("Too old model, we are not going to put our reputation under risk");
        
        RuleFor(x => x.IssuerCountry)
            .NotEmpty().WithMessage("Issuer country is required");
        
        RuleFor(x => x.PassengerCapacity)
            .NotEmpty().WithMessage("Passenger capacity is required")
            .GreaterThan(0).WithMessage("Passenger capacity must be greater than 0");
        
        RuleFor(x => x.TankCapacity)
            .GreaterThan(0).When(x => x.TankCapacity.HasValue).WithMessage("Tank capacity must be greater than 0");
    }
}
