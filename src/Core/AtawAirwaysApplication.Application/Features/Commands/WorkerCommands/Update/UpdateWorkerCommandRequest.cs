using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.WorkerCommands.Update;

public sealed record UpdateWorkerCommandRequest(
    Guid Id,
    string FirstName,
    string? MiddleName,
    string LastName,
    DateOnly DateOfBirth,
    Gender Gender,
    string Email,
    string PhoneNumber,
    string PassportNumber,
    string PassportIssuerCountry,
    DateOnly PassportExpirationDate,
    Guid PositionId,
    Guid AirportId) : IRequest<IResult>;
