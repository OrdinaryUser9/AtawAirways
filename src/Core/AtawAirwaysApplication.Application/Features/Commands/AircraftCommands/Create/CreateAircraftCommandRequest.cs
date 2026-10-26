using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AircraftCommands.Create;

public sealed record CreateAircraftCommandRequest
    (string RegistrationNumber,
    string Model,
    string Manufacturer,
    int ManufactureYear,
    string IssuerCountry,
    int PassengerCapacity,
    int? TankCapacity) : IRequest<IResult>;
