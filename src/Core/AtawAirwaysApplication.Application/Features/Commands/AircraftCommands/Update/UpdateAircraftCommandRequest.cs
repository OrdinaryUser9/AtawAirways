using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AircraftCommands.Update;

public sealed record UpdateAircraftCommandRequest
    (Guid AircraftId,
    string RegistrationNumber,
    string Model,
    string Manufacturer,
    int ManufactureYear,
    string IssuerCountry,
    int PassengerCapacity,
    int? TankCapacity) : IRequest<IResult>;
