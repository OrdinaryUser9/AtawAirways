using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AirportCommands.Create;

public sealed record CreateAirportCommandRequest
    (string Name,
    string City,
    string CountryCode) : IRequest<IResult>;
