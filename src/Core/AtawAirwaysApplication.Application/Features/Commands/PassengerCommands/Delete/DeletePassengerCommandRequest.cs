using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.PassengerCommands.Delete;

public sealed record DeletePassengerCommandRequest(
    Guid Id) : IRequest<IResult>;
