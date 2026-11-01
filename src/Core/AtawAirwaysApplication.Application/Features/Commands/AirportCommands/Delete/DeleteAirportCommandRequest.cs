using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AirportCommands.Delete;

public sealed record DeleteAirportCommandRequest
    (Guid Id) : IRequest<IResult>;
