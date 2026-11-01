using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.WorkerCommands.Update;

public class UpdateWorkerCommandValidator : AbstractValidator<UpdateWorkerCommandRequest>
{
    public UpdateWorkerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Worker ID is required.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

        RuleFor(x => x.DateOfBirth)
            .LessThan(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Date of birth must be in the past.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Invalid gender selection.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.");

        RuleFor(x => x.PassportNumber)
            .NotEmpty().WithMessage("Passport number is required.")
            .MaximumLength(20).WithMessage("Passport number cannot exceed 20 characters.");

        RuleFor(x => x.PassportIssuerCountry)
            .NotEmpty().WithMessage("Passport issuer country is required.")
            .MaximumLength(50).WithMessage("Issuer country cannot exceed 50 characters.");

        RuleFor(x => x.PassportExpirationDate)
            .GreaterThan(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Passport expiration date must be in the future.");

        RuleFor(x => x.PositionId)
            .NotEmpty().WithMessage("Position ID is required.");

        RuleFor(x => x.AirportId)
            .NotEmpty().WithMessage("Airport ID is required.");
    }
}
