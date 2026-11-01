using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.PassengerCommands.Update;

public sealed record UpdatePassengerCommandRequest(
    Guid Id,
    string FirstName,
    string? MiddleName,
    string? LastName,
    DateOnly DateOfBirth,
    Gender Gender,
    string Email,
    string PhoneNumber,
    string PassportNumber,
    string PassportIssuerCountry,
    DateOnly PassportExpirationDate) : IRequest<IResult>;
